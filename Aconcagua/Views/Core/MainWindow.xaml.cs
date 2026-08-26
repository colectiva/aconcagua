using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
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

        private readonly AuthService _authService;
        private readonly CompanyService _companyService;
        private readonly DockService _dockService;
        private readonly ItineraryService _itineraryService;
        private readonly QueryService _queryService;
        private readonly RouteService _routeService;

        public readonly ItineraryLocalRepository itineraryLocalRepository;
        public readonly RouteLocalRepository routeLocalRepository;
        public readonly MarkerDesignRepository _markerRepository;
        private readonly MapOverlayServiceImpl _mos;
        private readonly ShareHelper sh;
        private readonly StatusLogger s;

        private readonly MapService _mapService;

        TextBlock LoggableWindow.LogText => this.LogText;


        private Models.Classic.Dock? _pendingTripOrigin = null;

        private PointLatLng _rightClickPosition { get; set; }


        public MainWindow(DockService dockService, ItineraryService itineraryService, CompanyService companyService, RouteService routeService, QueryService queryService, AuthService authService, SecurityService securityService, MapService mapService) {
            InitializeComponent();

            _mapService = mapService;
            _mapService.Init(MapControl);

            _authService = authService;
            _companyService = companyService;
            _dockService = dockService;
            _itineraryService = itineraryService;
            _routeService = routeService;
            _queryService = queryService;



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

        [Obsolete] // Menu
        public void OpenDockPanel() {
            var panel = new Aconcagua.Views.Dock.Panels.DockPanel(_dockService, _markerRepository);
            SidePanelContent.Content = panel;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();

        }

        [Obsolete] // RouteLocalRepository, Menu
        private void RouteLocalRepository_OnRouteStateChanged(object? sender, Models.Classic.Route? e) {
            this.mainMenu.RouteLocalRepository_OnRouteStateChanged(sender, e);
        }

        /* // TODO: Implementar en el menú principal

        [Obsolete] // Menu, Map, Polygon
        private void BtnStartDrawing_Click(object sender, RoutedEventArgs e) {
            _polygonHelper.StartDrawing();
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            s.Log("Modo dibujo activado. Haz clic izquierdo para añadir puntos.");
        }

        [Obsolete] // Menu, Map, Polygon
        private void BtnFinishDrawing_Click(object sender, RoutedEventArgs e) {
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            _polygonHelper.FinishDrawing("Zona Norte"); // Puedes abrir un InputBox para pedir el nombre
            s.Log("Polígono guardado.");
        } // */

        



        [Obsolete] // Trip
        private void MarkerRepository_OnCalculateTripOriginSelected(Models.Classic.Dock originDock) {
            SelectOriginOfTrip(originDock);
        }


        [Obsolete] // Trip
        private void MarkerRepository_OnDockLeftClicked(Models.Classic.Dock destinationDock) {
            SelectDestinationOfTrip(destinationDock);
        }



        [Obsolete] // Menu (?)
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


        [Obsolete] // Map
        private void MapContextMenu_Opened(object sender, RoutedEventArgs e) {
            var mousePosition = Mouse.GetPosition(MapControl);
            _rightClickPosition = MapControl.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);

        }



        [Obsolete] // Map
        private async void MenuNewDock_Click(object sender, RoutedEventArgs e) {
            var editWindow = new DockCreateWindow(_rightClickPosition, _dockService) {
                Owner = this
            };
            bool? result = editWindow.ShowDialog();
            if (result == true) {
                await _markerRepository.RefreshDocks();
            }
        }


        [Obsolete] // Menu
        public async Task Menu_RefreshDocks(object sender, RoutedEventArgs e) {
            await _markerRepository.RefreshDocks();
        }


        [Obsolete] // Menu, Map
        public void Menu_ClearDocks(object sender, RoutedEventArgs e) {
            _markerRepository.Clear();
        }


        [Obsolete] // Menu, Map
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

        }


        [Obsolete] // Login
        private void LoginMenuItem_Click(object sender, RoutedEventArgs e) {
            OpenLoginModal();
        }


        [Obsolete] // Menu
        public void ItinerariesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new ItineraryListWindow(_itineraryService, s, itineraryLocalRepository);
            SidePanelContent.Content = itineraryControl;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();
        }


        [Obsolete] // Menu
        private void CopyCoords_GMap_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.coordsToGoogleMapString(_rightClickPosition));
        }



        [Obsolete] // Menu
        private void CopyCoords_Human_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintCoords(_rightClickPosition));
        }



        [Obsolete] // Menu
        private void CopyCoords_Lat_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLat(_rightClickPosition));
        }



        [Obsolete] // Menu
        private void CopyCoords_Lon_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLng(_rightClickPosition));
        }




        [Obsolete] // Menu
        private void ItineraryClearMenuItem_Click(object sender, RoutedEventArgs e) {
            itineraryLocalRepository.ClearCurrentItinerary();
        }



        [Obsolete] // Menu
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


        [Obsolete] // Menu
        public void RoutesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new RouteListWindow(this.MapControl, _markerRepository, _routeService, s, routeLocalRepository, _companyService);
            R1PanelContent.Content = null;
            R1PanelContainer.Visibility = Visibility.Collapsed;
            SidePanelContent.Content = itineraryControl;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();
        }

        [Obsolete] // Menu
        public void ItineraryPropertiesShow() {
            if(itineraryLocalRepository.current != null) {
                var panel = new ItineraryPropertiesView();
                panel.Load(itineraryLocalRepository.current);
                R1PanelContainer.Visibility = Visibility.Visible;
                R1PanelContent.Content = panel;
                UpdatePanelsLayout();
            }
        }

        [Obsolete] // Menu
        public void RoutePropertiesShow() {
            if (routeLocalRepository.current != null) {
                var panel = new RoutePropertiesView();
                panel.Load(routeLocalRepository.current);
                R1PanelContainer.Visibility = Visibility.Visible;
                R1PanelContent.Content = panel;
                UpdatePanelsLayout();
            }
        }

        [Obsolete] // Menu
        private void RoutesClearMenuItem_Click(object sender, RoutedEventArgs e) {
            routeLocalRepository.ClearCurrentRoute();
        }



        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
            // ConfigureMap();
            OpenLoginModal();
            await _markerRepository.RefreshDocks();
        }

        [Obsolete]
        private void MapControl_OnMapZoomChanged() {
            bool showLabels = MapControl.Zoom >= 15;

            foreach (var marker in MapControl.Markers) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.LabelBorder.Visibility = showLabels ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }



        [Obsolete]
        private void ItineraryLocalRepository_OnItineraryStateChanged(object? sender, Itinerary? data) {
            this.mainMenu.ItineraryLocalRepository_OnItineraryStateChanged(sender, data);
        }


        [Obsolete]
        private void SelectOriginOfTrip(Models.Classic.Dock originDock) {
            _pendingTripOrigin = originDock;
            MapControl.Cursor = Cursors.Cross;
            s.Log($"Origen: {originDock.Name}. Haz clic izquierdo en el muelle de destino.");
        }


        [Obsolete]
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
        
        [Obsolete]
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
        

        [Obsolete]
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