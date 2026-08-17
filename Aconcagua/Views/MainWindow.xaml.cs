using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using Aconcagua.Views;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Route;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua {
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window, LoggableWindow {
        TextBlock LoggableWindow.LogText => this.LogText;
        private readonly CompanyService _companyService;
        private readonly DockService _dockService;
        private readonly ItineraryService _itineraryService;
        private readonly ItineraryLocalRepository itineraryLocalRepository;
        private readonly RouteLocalRepository routeLocalRepository;
        private readonly MarkerDesignRepository _markerRepository;
        private readonly MapOverlayService _mos;
        private readonly QueryService _queryService;
        private readonly RouteService _routeService;
        private readonly ShareHelper sh;
        private readonly StatusLogger s; 
        
        private Models.Dock? _pendingTripOrigin = null;


        public MainWindow(DockService dockService, ItineraryService itineraryService, CompanyService companyService, RouteService routeService, QueryService queryService) {
            InitializeComponent();
            _companyService = companyService;
            _dockService = dockService;
            _itineraryService = itineraryService;
            _routeService = routeService;
            _queryService = queryService;

            s = new StatusLogger(this);
            sh = new ShareHelper(s);
            _markerRepository = new MarkerDesignRepository(MapControl, _dockService, s);
            _mos = new MapOverlayService(MapControl);
            _mos.OnGroupsChanged += (s, e) => RebuildLayersMenu();
            this.itineraryLocalRepository = new ItineraryLocalRepository(_mos, MapControl, _itineraryService, _markerRepository);
            this.routeLocalRepository = new RouteLocalRepository(_mos, MapControl, _routeService, _markerRepository);
            _markerRepository.OnItineraryCreationRequested += MarkerRepository_OnItineraryCreationRequested;
            this.itineraryLocalRepository.OnItineraryStateChanged += ItineraryLocalRepository_OnItineraryStateChanged;
            _markerRepository.OnCalculateTripOriginSelected += MarkerRepository_OnCalculateTripOriginSelected;
            _markerRepository.OnDockLeftClicked += MarkerRepository_OnDockLeftClicked;



        }

        private void MarkerRepository_OnCalculateTripOriginSelected(Models.Dock originDock) {
            _pendingTripOrigin = originDock;
            MapControl.Cursor = Cursors.Cross; // Cambiamos el cursor para dar feedback visual
            s.Log($"Origen: {originDock.Name}. Haz clic izquierdo en el muelle de destino.");
        }

        // 4. Manejar el clic izquierdo en un muelle (Destino)
        private void MarkerRepository_OnDockLeftClicked(Models.Dock destinationDock) {
            // Solo actuamos si estamos en "modo selección de viaje"
            if (_pendingTripOrigin != null) {

                if (_pendingTripOrigin.Id == destinationDock.Id) {
                    s.Log("El destino no puede ser igual al origen. Seleccione otro muelle.");
                    return;
                }

                s.Log($"Calculando viaje desde {_pendingTripOrigin.Name} hasta {destinationDock.Name}...");

                // Instanciar y mostrar la ventana
                var nextTripWindow = new Aconcagua.Views.Query.NextTripWindow(_pendingTripOrigin, destinationDock, _queryService) {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                nextTripWindow.Show();

                // Limpiar el estado y restaurar el cursor
                _pendingTripOrigin = null;
                MapControl.Cursor = Cursors.Arrow;
            }
        }

        private void RebuildLayersMenu() {
            MenuCapas.Items.Clear();

            var activeGroups = _mos.ActiveGroups.ToList();

            if (!activeGroups.Any()) {
                MenuCapas.Items.Add(new MenuItem { Header = "(Sin capas activas)", IsEnabled = false });
                return;
            }

            foreach (var groupId in activeGroups) {
                // Opción individual por cada capa
                var layerItem = new MenuItem {
                    Header = $"Capa '{groupId}'"
                };

                var deleteSubItem = new MenuItem {
                    Header = "Borrar"
                };

                // Al hacer clic en Borrar, eliminamos esa capa específica
                deleteSubItem.Click += (_s, e) => {
                    _mos.ClearGroup(groupId);
                    s.Log($"Capa '{groupId}' eliminada.");
                };

                layerItem.Items.Add(deleteSubItem);
                MenuCapas.Items.Add(layerItem);
            }

            // Agregar botón global de "Limpiar todas las capas" al final
            MenuCapas.Items.Add(new Separator());

            var clearAllItem = new MenuItem { Header = "Borrar todas las capas" };
            clearAllItem.Click += (_s, e) => {
                _mos.ClearAll();
                s.Log("Se eliminaron todas las capas.");
            };

            MenuCapas.Items.Add(clearAllItem);
        }

        private PointLatLng _rightClickPosition { get; set; }


        private void MapContextMenu_Opened(object sender, RoutedEventArgs e) {
            var mousePosition = Mouse.GetPosition(MapControl);
            _rightClickPosition = MapControl.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);

        }

        private async void MenuNewDock_Click(object sender, RoutedEventArgs e) {
            //MessageBox.Show($"Posición inicial #newdockclick: Lat: {_rightClickPosition.Lat}, Lng: {_rightClickPosition.Lng}", "Información", MessageBoxButton.OK, MessageBoxImage.Information);
            var editWindow = new DockCreateWindow(_rightClickPosition, _dockService) {
                Owner = this
            };
            bool? result = editWindow.ShowDialog();
            if (result == true) {
                await _markerRepository.RefreshDocks();
            }
        }

        private void OpenLoginModal() {
            var loginWindow = App.ServiceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Owner = this;

            bool? result = loginWindow.ShowDialog();

            if (result == true) {
                s.Log("¡Bienvenido! Has iniciado sesión correctamente.");
            }
        }

        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
            ConfigureMap();
            // OpenLoginModal();

            await _markerRepository.RefreshDocks();

            // TODO: Quitar
            //await routeLocalRepository.LoadRoute(2);


        }

        private void MapControl_OnMapZoomChanged() {
            bool showLabels = MapControl.Zoom >= 15;

            foreach (var marker in MapControl.Markers) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.LabelBorder.Visibility = showLabels ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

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
        }

        private async void Menu_RefreshDocks(object sender, RoutedEventArgs e) {
            await _markerRepository.RefreshDocks();
        }

        private void Menu_ClearDocks(object sender, RoutedEventArgs e) {
            _markerRepository.Clear();
        }


        private async void ContextMenu_getNearestDocksFromLocation(object sender, RoutedEventArgs e) {
            s.Log("Cargando...");
            _mos.ClearGroup("nearest_docks");
            List<Models.Dock> nearestDocks = await _dockService.NearestDocks(_rightClickPosition, 5);

            if (nearestDocks == null || nearestDocks.Count == 0) {
                s.Log("No se encontraron muelles cercanos.");
                return;
            }

            foreach (var dock in nearestDocks) {
                _markerRepository.AddOrUpdate(dock);
                _mos.DrawRouteWithDistance("nearest_docks", _rightClickPosition, dock.Position, dock.Distance.ToString());
            }

            s.Log($"Se trazaron rutas a los {nearestDocks.Count} muelles más cercanos.");
        }

        private void LoginMenuItem_Click(object sender, RoutedEventArgs e) {
            OpenLoginModal();
        }

        private void ItinerariesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var window = new ItineraryListWindow(MapControl, _markerRepository, _itineraryService, s, itineraryLocalRepository);
            window.Owner = this;
            window.Show();
        }

        private void CopyCoords_GMap_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.coordsToGoogleMapString(_rightClickPosition));
        }

        private void CopyCoords_Human_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintCoords(_rightClickPosition));
        }

        private void CopyCoords_Lat_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLat(_rightClickPosition));
        }

        private void CopyCoords_Lon_Click(object sender, RoutedEventArgs e) {
            sh.Copy(Culture.prettyPrintLng(_rightClickPosition));
        }

        private async void MarkerRepository_OnItineraryCreationRequested(DockMarker dockMarker) {
            var createWindow = new CreateItineraryWindow(dockMarker.DockData, _itineraryService) {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (createWindow.ShowDialog() == true) {
                var nuevoItinerario = createWindow.CreatedItinerary;

                //dockMarker.SetItineraryMode(true);
                //dockMarker.setFirstStopover();
                if(nuevoItinerario == null) {
                    s.Log("No se creó el itinerario. ");
                    return;
                }

                await itineraryLocalRepository.LoadItinerary(nuevoItinerario);

                s.Log($"Itinerario '{nuevoItinerario.Name}' creado e iniciado en {dockMarker.DockData.Name}.");
            }
        }

        private void ItineraryClearMenuItem_Click(object sender, RoutedEventArgs e) {
            itineraryLocalRepository.ClearCurrentItinerary();
        }

        private void ItineraryLocalRepository_OnItineraryStateChanged(object? sender, ItineraryDto? data) {
            Dispatcher.Invoke(() => {
                var visibility = data != null ? Visibility.Visible : Visibility.Collapsed;
                CreateRouteFromSelectedItineraryMenuItem.Visibility = visibility;
                CreateRouteFromSelectedItineraryMenuSeparator.Visibility = visibility;
            });
        }

        private void CreateRouteFromSelectedItineraryMenuItem_Click(object sender, RoutedEventArgs e) {
            if (itineraryLocalRepository.current == null) return;
            var w = new RouteCreationWindow(itineraryLocalRepository.current, _companyService, _routeService) {
                Owner = this
            };
            w.ShowDialog();
            // 
        }

        private void RoutesListMenuItem_Click(object sender, RoutedEventArgs e) {
            var window = new RouteListWindow(MapControl, _markerRepository, _routeService, s, routeLocalRepository, _companyService);
            window.Owner = this;
            window.Show();
        }

        private void RoutesClearMenuItem_Click(object sender, RoutedEventArgs e) {
            routeLocalRepository.ClearCurrentRoute();
        }
    }



}