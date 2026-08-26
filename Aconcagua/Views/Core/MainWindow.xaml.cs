using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map.Impl;
using Aconcagua.Views;
using Aconcagua.Views.App;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Route;
using Aconcagua.Views.Security;
using Aconcagua.Views.Shared.Map;
using GMap.NET;
using GMap.NET.MapProviders;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aconcagua {
    /// <summary>
    /// Ventana principal. 
    /// </summary>
    public partial class MainWindow : Window, LoggableWindow {

        #region Servicios
        private readonly AuthService _authService;
        private readonly CompanyService _companyService;
        private readonly DockService _dockService;
        private readonly ItineraryService _itineraryService;
        private readonly QueryService _queryService;
        private readonly RouteService _routeService;
        private readonly SecurityService _securityService;
        #endregion

        #region Servicios locales
        public readonly ItineraryLocalRepository itineraryLocalRepository;
        public readonly RouteLocalRepository routeLocalRepository;
        public readonly MarkerDesignRepository _markerRepository;
        private readonly MapOverlayServiceImpl _mos;
        private readonly PolygonHelper _polygonHelper;
        private readonly ShareHelper sh;
        private readonly StatusLogger s;
        #endregion

        #region Elementos del UI
        TextBlock LoggableWindow.LogText => this.LogText;

        #endregion

        #region Propiedades

        /// <summary>
        /// Muelle de origen para consulta de próximo horario
        /// </summary>
        private Models.Classic.Dock? _pendingTripOrigin = null;

        /// <summary>
        /// Coordenadas del último click derecho del mouse
        /// </summary>
        private PointLatLng _rightClickPosition { get; set; }

        #endregion

        public MainWindow(DockService dockService, ItineraryService itineraryService, CompanyService companyService, RouteService routeService, QueryService queryService, AuthService authService, SecurityService securityService) {
            InitializeComponent();
            _authService = authService;
            _companyService = companyService;
            _dockService = dockService;
            _itineraryService = itineraryService;
            _routeService = routeService;
            _queryService = queryService;
            _securityService = securityService;
            _polygonHelper = new PolygonHelper(MapControl);
            _polygonHelper.OnPolygonRightClicked += PolygonHelper_OnPolygonRightClicked;

            s = new StatusLogger(this);
            sh = new ShareHelper(s);
            _markerRepository = new MarkerDesignRepository(MapControl, _dockService, s);
            _mos = new MapOverlayServiceImpl(MapControl);
            _mos.OnGroupsChanged += (s, e) => RebuildLayersMenu();
            this.itineraryLocalRepository = new ItineraryLocalRepository(_mos, MapControl, _itineraryService, _markerRepository);
            this.routeLocalRepository = new RouteLocalRepository(_mos, MapControl, _routeService, _markerRepository);
            this.routeLocalRepository.OnRouteStateChanged += RouteLocalRepository_OnRouteStateChanged;
            _markerRepository.OnItineraryCreationRequested += MarkerRepository_OnItineraryCreationRequested;
            this.itineraryLocalRepository.OnItineraryStateChanged += ItineraryLocalRepository_OnItineraryStateChanged;
            _markerRepository.OnCalculateTripOriginSelected += MarkerRepository_OnCalculateTripOriginSelected;
            _markerRepository.OnDockLeftClicked += MarkerRepository_OnDockLeftClicked;



        }

        public void OpenDockPanel() {
            var panel = new Aconcagua.Views.Dock.Panels.DockPanel(_dockService, _markerRepository);
            SidePanelContent.Content = panel;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();

        }

        private void RouteLocalRepository_OnRouteStateChanged(object? sender, Models.Classic.Route? e) {
            this.mainMenu.RouteLocalRepository_OnRouteStateChanged(sender, e);
        }


        #region Eventos

        private void MapControl_MouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
            if (_polygonHelper.IsDrawing) {
                var mousePosition = e.GetPosition(MapControl);
                var latLng = MapControl.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);
                _polygonHelper.AddPoint(latLng);
                e.Handled = true;
            }
        }

        private void BtnStartDrawing_Click(object sender, RoutedEventArgs e) {
            _polygonHelper.StartDrawing();
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            s.Log("Modo dibujo activado. Haz clic izquierdo para añadir puntos.");
        }

        private void BtnFinishDrawing_Click(object sender, RoutedEventArgs e) {
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            _polygonHelper.FinishDrawing("Zona Norte"); // Puedes abrir un InputBox para pedir el nombre
            s.Log("Polígono guardado.");
        }

        private void PolygonHelper_OnPolygonRightClicked(PolygonModel polygon, PointLatLng clickPosition) {
            s.Log($"Clic derecho en polígono: {polygon.Name}");
        }

        #region Eventos de MarkerRepository

        private void MarkerRepository_OnCalculateTripOriginSelected(Models.Classic.Dock originDock) {
            SelectOriginOfTrip(originDock);
        }

        private void MarkerRepository_OnDockLeftClicked(Models.Classic.Dock destinationDock) {
            SelectDestinationOfTrip(destinationDock);
        }


        /// <summary>
        /// Al iniciar un itinerario en un muelle: Abre la ventana <em>CreateItineraryWindow</em>
        /// </summary>
        /// <param name="dockMarker"></param>
        private async void MarkerRepository_OnItineraryCreationRequested(DockMarker dockMarker) {
            var createWindow = new CreateItineraryWindow(dockMarker.DockData, _itineraryService) {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (createWindow.ShowDialog() == true) {
                var nuevoItinerario = createWindow.CreatedItinerary;

                if (nuevoItinerario == null) {
                    s.Log("No se creó el itinerario. ");
                    return;
                }

                await itineraryLocalRepository.LoadItinerary(nuevoItinerario);

                s.Log($"Itinerario '{nuevoItinerario.Name}' creado e iniciado en {dockMarker.DockData.Name}.");
            }
        }

        #endregion

        #region Menú Contextual

        /// <summary>
        /// Al abrir el menú contextual: Captura la latitud y longitud del puntero
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void MapContextMenu_Opened(object sender, RoutedEventArgs e) {
            var mousePosition = Mouse.GetPosition(MapControl);
            _rightClickPosition = MapControl.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);

        }

        #region Opciones

        /// <summary>
        /// Opción "Nuevo muelle": Abre la ventana de creación de muelles
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void MenuNewDock_Click(object sender, RoutedEventArgs e) {
            var editWindow = new DockCreateWindow(_rightClickPosition, _dockService) {
                Owner = this
            };
            bool? result = editWindow.ShowDialog();
            if (result == true) {
                await _markerRepository.RefreshDocks();
            }
        }

        /// <summary>
        /// Opción "Muelles" -> "Actualizar": Actualiza los muelles.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async Task Menu_RefreshDocks(object sender, RoutedEventArgs e) {
            await _markerRepository.RefreshDocks();
        }

        /// <summary>
        /// Opción "Muelles" -> "Limpiar": Elimina todos los marcadores de muelles
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void Menu_ClearDocks(object sender, RoutedEventArgs e) {
            _markerRepository.Clear();
        }

        /// <summary>
        /// Opción "Muelles cercanos": Busca y señala la distancia entre el puntero y los cinco muelles más cercanos.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void ContextMenu_getNearestDocksFromLocation(object sender, RoutedEventArgs e) {
            s.Log("Cargando...");
            _mos.ClearGroup("nearest_docks");
            await _dockService
                .FindNearestDocks(_rightClickPosition, 5)
                .Ok(data => {
                    if (data == null || data.Content.Count == 0) {
                        s.Log("No se encontraron muelles cercanos.");
                        return;
                    }
                    foreach (var dock in data.Content) {
                        _markerRepository.AddOrUpdate(dock);
                        _mos.DrawRouteWithDistance("nearest_docks", _rightClickPosition, dock.Position, dock.Distance.ToString());
                    }
                    s.Log($"Se trazaron rutas a los {data.Content.Count} muelles más cercanos.");
                })
                .RunAsync();

            /*
            List<Models.Dock> nearestDocks = await _dockService.NearestDocks(_rightClickPosition, 5);

            if (nearestDocks == null || nearestDocks.Count == 0) {
                s.Log("No se encontraron muelles cercanos.");
                return;
            }

            foreach (var dock in nearestDocks) {
                _markerRepository.AddOrUpdate(dock);
                _mos.DrawRouteWithDistance("nearest_docks", _rightClickPosition, dock.Position, dock.Distance.ToString());
            }

            s.Log($"Se trazaron rutas a los {nearestDocks.Count} muelles más cercanos."); //*/
        }

        /// <summary>
        /// Opción "Cuenta" -> "Iniciar sesión"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void LoginMenuItem_Click(object sender, RoutedEventArgs e) {
            OpenLoginModal();
        }

        /// <summary>
        /// Opción "Itinerarios" -> "Listar"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void ItinerariesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new ItineraryListWindow(_itineraryService, s, itineraryLocalRepository);
            SidePanelContent.Content = itineraryControl;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();
        }

        /// <summary>
        /// Opción "Copiar coordenadas" -> "Google Maps"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CopyCoords_GMap_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.coordsToGoogleMapString(_rightClickPosition));
        }


        /// <summary>
        /// Opción "Copiar coordenadas" -> "Formato Humano"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CopyCoords_Human_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintCoords(_rightClickPosition));
        }


        /// <summary>
        /// Opción "Copiar coordenadas" -> "Latitud"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CopyCoords_Lat_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLat(_rightClickPosition));
        }


        /// <summary>
        /// Opción "Copiar coordenadas" -> "Longitud"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void CopyCoords_Lon_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLng(_rightClickPosition));
        }



        /// <summary>
        /// Opción "Itinerarios" -> "Limpiar": Limpia los marcadores hechos por el itinerario seleccionado.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ItineraryClearMenuItem_Click(object sender, RoutedEventArgs e) {
            itineraryLocalRepository.ClearCurrentItinerary();
        }


        /// <summary>
        /// Opción "Crear ruta": Abre la ventana <em>RouteCreationWindow</em>.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public async Task CreateRouteFromSelectedItineraryMenuItem_Click() {
            if (itineraryLocalRepository.current == null) return;
            var w = new RouteCreationWindow(itineraryLocalRepository.current, _companyService, _routeService) {
                Owner = this
            };
            w.ShowDialog();
            if (w.DialogResult == true && w.Created != null) {
                await routeLocalRepository.LoadRoute(w.Created);
            }
        }

        /// <summary>
        /// Opción "Rutas" -> "Listar": Abre una <em>RouteListWindow</em>.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        public void RoutesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new RouteListWindow(this.MapControl, _markerRepository, _routeService, s, routeLocalRepository, _companyService);
            R1PanelContent.Content = null;
            R1PanelContainer.Visibility = Visibility.Collapsed;
            SidePanelContent.Content = itineraryControl;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();
        }

        public void ItineraryPropertiesShow() {
            if(itineraryLocalRepository.current != null) {
                var panel = new ItineraryPropertiesView();
                panel.Load(itineraryLocalRepository.current);
                R1PanelContainer.Visibility = Visibility.Visible;
                R1PanelContent.Content = panel;
                UpdatePanelsLayout();
            }
        }

        public void RoutePropertiesShow() {
            if (routeLocalRepository.current != null) {
                var panel = new RoutePropertiesView();
                panel.Load(routeLocalRepository.current);
                R1PanelContainer.Visibility = Visibility.Visible;
                R1PanelContent.Content = panel;
                UpdatePanelsLayout();
            }
        }

        /// <summary>
        /// Opción "Rutas" -> "Limpiar"
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void RoutesClearMenuItem_Click(object sender, RoutedEventArgs e) {
            routeLocalRepository.ClearCurrentRoute();
        }

        #endregion

        #region Eventos del mapa


        /// <summary>
        /// Al cargar el mapa: Comienza la carga inicial de muelles
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
            ConfigureMap();
            OpenLoginModal(); // TODO: Habilitar cuando se implemente autenticación
            await _markerRepository.RefreshDocks();
            // TODO BORRAR
            // ItinerariesListMenuItem_Click(null, null);
        }

        /// <summary>
        /// Al hacer zoom en el mapa: Visibiliza u oculta las etiquetas de los marcadores de los muelles
        /// </summary>
        private void MapControl_OnMapZoomChanged() {
            bool showLabels = MapControl.Zoom >= 15;

            foreach (var marker in MapControl.Markers) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.LabelBorder.Visibility = showLabels ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        #endregion

        #endregion

        #region Eventos de ItineraryLocalRepository

        /// <summary>
        /// Al cambiar el estado del itinerario seleccionado: Visibiliza u oculta opciones del menú contextual.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="data"></param>
        private void ItineraryLocalRepository_OnItineraryStateChanged(object? sender, Itinerary? data) {
            this.mainMenu.ItineraryLocalRepository_OnItineraryStateChanged(sender, data);
        }



        #endregion

        #endregion

        #region Métodos

        #region Consultas: Próximo Viaje

        /// <summary>
        /// Selecciona el primer muelle para calcular próximo viaje
        /// </summary>
        /// <param name="originDock">Muelle de inicio</param>
        private void SelectOriginOfTrip(Models.Classic.Dock originDock) {
            _pendingTripOrigin = originDock;
            MapControl.Cursor = Cursors.Cross;
            s.Log($"Origen: {originDock.Name}. Haz clic izquierdo en el muelle de destino.");
        }

        /// <summary>
        /// Selecciona el muelle de destino para calcular próximo viaje
        /// </summary>
        /// <param name="destinationDock">Muelle de destino</param>
        private void SelectDestinationOfTrip(Models.Classic.Dock destinationDock) {
            if (_pendingTripOrigin != null) {

                if (_pendingTripOrigin.Id == destinationDock.Id) {
                    s.Log("El destino no puede ser igual al origen. Seleccione otro muelle.");
                    return;
                }

                s.Log($"Calculando viaje desde {_pendingTripOrigin.Name} hasta {destinationDock.Name}...");

                var nextTripWindow = new Aconcagua.Views.Query.NextTripWindow(_pendingTripOrigin, destinationDock, _queryService) {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                nextTripWindow.Show();

                _pendingTripOrigin = null;
                MapControl.Cursor = Cursors.Arrow;
            }
        }
        #endregion

        #region Menú Contextual

        /// <summary>
        /// Configura el mapa
        /// </summary>
        private void ConfigureMap() {
            MapControl.Manager.Mode = AccessMode.ServerAndCache;
            GMapProvider.WebProxy = null;

            MapControl.MapProvider = GMapProviders.BingSatelliteMap;
            MapControl.CenterPosition = new PointLatLng(-34.385424, -58.561434);
            MapControl.ShowCenter = false;
            MapControl.InvertedMouseWheelZooming = false;
            MapControl.MinZoom = 2;
            MapControl.MaxZoom = 18;
            MapControl.Zoom = 15;
            MapControl.CanDragMap = true;
            MapControl.DragButton = MouseButton.Left;
            MapControl.IgnoreMarkerOnMouseWheel = true;
            MapControl.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
            MapControl.PreviewMouseLeftButtonDown += MapControl_MouseLeftButtonDown;

        }
        #endregion

        #region Seguridad

        /// <summary>
        /// Abre la ventana de inicio de sesión
        /// </summary>
        public void OpenLoginModal() {
            var credentialManager = new CredentialManager();
            var savedAccounts = credentialManager.LoadAccounts();

            Window windowToOpen;

            // Si hay cuentas guardadas, mostramos el selector. Si no, directo al Login manual.
            if (savedAccounts.Count > 0) {
                windowToOpen = new AccountSelectorWindow(_authService);
            } else {
                windowToOpen = new LoginWindow(_authService);
            }

            windowToOpen.Owner = this;

            if (windowToOpen.ShowDialog() == true) {
                s.Log("¡Bienvenido! Has iniciado sesión correctamente.");
            }
        }
        #endregion

        #region Mapa
        /// <summary>
        /// Reconstruye el menú de capas
        /// </summary>
        private void RebuildLayersMenu() {
            // MenuCapas.Items.Clear(); // #MenuIteme

            var activeGroups = _mos.ActiveGroups.ToList();

            if (!activeGroups.Any()) {
                // MenuCapas.Items.Add(new MenuItem { Header = "(Sin capas activas)", IsEnabled = false });  // #MenuIteme
                return;
            }

            foreach (var groupId in activeGroups) {
                var layerItem = new MenuItem {
                    Header = $"Capa '{groupId}'"
                };

                var deleteSubItem = new MenuItem {
                    Header = "Borrar"
                };

                deleteSubItem.Click += (_s, e) => {
                    _mos.ClearGroup(groupId);
                    s.Log($"Capa '{groupId}' eliminada.");
                };

                layerItem.Items.Add(deleteSubItem);
                // #MenuIteme MenuCapas.Items.Add(layerItem);
            }

            // #MenuIteme MenuCapas.Items.Add(new Separator());

            var clearAllItem = new MenuItem { Header = "Borrar todas las capas" };
            clearAllItem.Click += (_s, e) => {
                _mos.ClearAll();
                s.Log("Se eliminaron todas las capas.");
            };

            // #MenuIteme MenuCapas.Items.Add(clearAllItem);
        }

        #endregion

        #endregion

        public void VersionMenuItem_Click(object sender, RoutedEventArgs e) {
            var window = new VersionWindow() {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.ShowDialog();
        }

        private void AccountsMenuItem_Click(object sender, RoutedEventArgs e) {
            /* var window = new UserListWindow(this._securityService) {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterScreen
            };
            window.Show(); //*/
        }

        public void UpdatePanelsLayout() {
            bool isTopVisible = SidePanelContainer.Visibility == Visibility.Visible;
            bool isBottomVisible = R1PanelContainer.Visibility == Visibility.Visible;

            if (isTopVisible && isBottomVisible) {
                // AMBOS VISIBLES: Repartir el espacio y mostrar el splitter
                TopRowDefinition.Height = new GridLength(1.5, GridUnitType.Star);
                BottomRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                SplitterRowDefinition.Height = GridLength.Auto;
                VerticalGridSplitter.Visibility = Visibility.Visible;
            } else if (isTopVisible) {
                // SOLO SUPERIOR: Ocupar todo el espacio
                TopRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                BottomRowDefinition.Height = new GridLength(0);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            } else if (isBottomVisible) {
                // SOLO INFERIOR: Ocupar todo el espacio
                TopRowDefinition.Height = new GridLength(0);
                BottomRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            } else {
                // NINGUNO VISIBLE
                TopRowDefinition.Height = new GridLength(0);
                BottomRowDefinition.Height = new GridLength(0);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            }
        }

        public void CloseSidePanel(string p) {
            if(p == "R0") {
                SidePanelContent.Content = null;
                SidePanelContainer.Visibility = Visibility.Collapsed;
            } else if(p == "R1") {
                R1PanelContainer.Visibility = Visibility.Collapsed;
                R1PanelContent.Content = null;
            }

            UpdatePanelsLayout();
        }

        private void SidePanelContainer_Close(object sender, Views.Shared.Controls.PanelCloseEventArgs e) {
            CloseSidePanel(e.PanelName);
        }
    }

}