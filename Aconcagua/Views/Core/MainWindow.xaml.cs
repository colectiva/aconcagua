using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
using Aconcagua.Views;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Route;
using Aconcagua.Views.Shared.Map;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aconcagua {
    /// <summary>
    /// Ventana principal. 
    /// </summary>
    public partial class MainWindow : Window, LoggableWindow {

        private readonly AuthService _authService;
        private readonly ItineraryService _itineraryService;
        private readonly QueryService _queryService;

        public readonly ItineraryLocalRepository itineraryLocalRepository;
        public readonly RouteLocalRepository routeLocalRepository;
        public readonly MarkerDesignRepository _markerRepository;

        private readonly StatusLogger s;

        private readonly MapFunService _funService;
        private readonly MapService _mapService;

        TextBlock LoggableWindow.LogText => this.LogText;


        private Models.Classic.Dock? _pendingTripOrigin = null;



        public MainWindow(
            ItineraryService itineraryService,
            ItineraryLocalRepository itineraryLocalRepository,
            RouteLocalRepository routeLocalRepository,
            QueryService queryService, 
            AuthService authService, 
            MapService mapService,
            MarkerDesignRepository markerRepository,
            MapFunService fs
        ) {
            InitializeComponent();

            _mapService = mapService;
            _mapService.Init(MapControl);

            _authService = authService;
            _funService = fs;
            _itineraryService = itineraryService;
            _queryService = queryService;



            s = new StatusLogger(this);
            
            _markerRepository = markerRepository;

            //_mos.OnGroupsChanged += (s, e) => RebuildLayersMenu();

            this.itineraryLocalRepository = itineraryLocalRepository;
            this.routeLocalRepository = routeLocalRepository;
            
            
            _markerRepository.OnItineraryCreationRequested += MarkerRepository_OnItineraryCreationRequested;
            _markerRepository.OnCalculateTripOriginSelected += MarkerRepository_OnCalculateTripOriginSelected;
            _markerRepository.OnDockLeftClicked += MarkerRepository_OnDockLeftClicked;



        }

        [Obsolete] // Menu
        public void OpenDockPanel() {
            var panel = new Aconcagua.Views.Dock.Panels.DockPanel();
            SidePanelContent.Content = panel;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();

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


        /* [Obsolete] // Map
        private void MapContextMenu_Opened(object sender, RoutedEventArgs e) {
            var mousePosition = Mouse.GetPosition(MapControl);
            _rightClickPosition = MapControl.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);

        } //*/



        [Obsolete] // Map
        private async void MenuNewDock_Click(object sender, RoutedEventArgs e) {
            var editWindow = new DockCreateWindow(_mapService.RightClick) {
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
            await _funService.findNearbyDocks();
        } 


        [Obsolete] // Login
        private void LoginMenuItem_Click(object sender, RoutedEventArgs e) {
            OpenLoginModal();
        }


        [Obsolete] // Menu
        public void ItinerariesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new ItineraryListWindow();
            SidePanelContent.Content = itineraryControl;
            SidePanelContainer.Visibility = Visibility.Visible;
            UpdatePanelsLayout();
        }


        [Obsolete] // Menu
        private void CopyCoords_GMap_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyCoords__GoogleMapStyle();
        }



        [Obsolete] // Menu
        private void CopyCoords_Human_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyCoords__HumanStyle();
        }



        [Obsolete] // Menu
        private void CopyCoords_Lat_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyLatitude();
        }



        [Obsolete] // Menu
        private void CopyCoords_Lon_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyLongitude();
        }




        [Obsolete] // Menu
        private void ItineraryClearMenuItem_Click(object sender, RoutedEventArgs e) {
            itineraryLocalRepository.ClearCurrentItinerary();
        }



        [Obsolete] // Menu
        public async Task CreateRouteFromSelectedItineraryMenuItem_Click() {
            if (itineraryLocalRepository.current == null) return;
            var w = new RouteCreationWindow() {
                Owner = this
            };
            w.ShowDialog();
            if (w.DialogResult == true && w.Created != null) {
                await routeLocalRepository.LoadRoute(w.Created);
            }
        }


        [Obsolete] // Menu
        public void RoutesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var itineraryControl = new RouteListWindow();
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
            //await _markerRepository.RefreshDocks();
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
        
        /* Funcionalidad de capas. Obsoleto tras renovación de menú
         * TODO: Implementar en el menú más adelante.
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

        //*/
        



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