using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using Aconcagua.Views;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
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
    public partial class MainWindow : Window {
        private readonly IDockService _dockService;
        private readonly MarkerDesignRepository _markerRepository;


        public MainWindow(IDockService dockService) {
            InitializeComponent();
            _dockService = dockService;
            _markerRepository = new MarkerDesignRepository(MapControl, _dockService);
            Log("");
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
                Log("¡Bienvenido! Has iniciado sesión correctamente.");
            }
        }

        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
            ConfigureMap();
            OpenLoginModal();

            await _markerRepository.RefreshDocks();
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


        public void Log(string message) {
            this.LogText.Text = message;
            // Wait for 5 seconds and then clear the log
            var timer = new System.Windows.Threading.DispatcherTimer {
                Interval = TimeSpan.FromSeconds(5)
            };
            timer.Tick += (s, e) => {
                this.LogText.Text = string.Empty;
                timer.Stop();
            };
        }
        private async void MenuItem_Click(object sender, RoutedEventArgs e) {
            await _markerRepository.RefreshDocks();
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e) {
            _markerRepository.Clear();
            Log("Se han eliminado todos los muelles del mapa. ");
        }

        private async void MenuItem_Click_2(object sender, RoutedEventArgs e) {
            Log("Cargando...");
            List<Models.Dock> nearestDocks = await _dockService.NearestDocks(_rightClickPosition, 5);

            if (nearestDocks == null || nearestDocks.Count == 0) {
                Log("No se encontraron muelles cercanos.");
                return;
            }

            // 2. Dibujar el punto de origen (donde el usuario hizo clic derecho)
            var originShape = new Ellipse {
                Width = 14,
                Height = 14,
                Fill = Brushes.Red,
                Stroke = Brushes.White,
                StrokeThickness = 2
            };

            var originMarker = new GMapMarker(_rightClickPosition) {
                Shape = originShape,
                Offset = new System.Windows.Point(-7, -7), // Centrar el círculo (mitad del Width/Height)
                ZIndex = 100 // Asegurar que quede por encima de las líneas
            };
            MapControl.Markers.Add(originMarker);

            //bool a = false;
            // 3. Iterar sobre cada muelle cercano
            foreach (var dock in nearestDocks) {
                //if (!a) { MessageBox.Show($"{dock.Name}: {dock.Distance.Kilometers?.ToString("F2")} km"); a = true; }
                _markerRepository.AddOrUpdate(dock);

                // B. Crear la línea que conecta el origen con el muelle
                var routePoints = new List<PointLatLng> { _rightClickPosition, dock.Position };
                var route = new GMapRoute(routePoints) {
                    Shape = new Path {
                        Stroke = SystemColors.HighlightBrush, // Azul clásico de selección de Windows
                        StrokeThickness = 2,
                        StrokeDashArray = new DoubleCollection { 4, 2 }, // Hacer que la línea sea punteada
                        Opacity = 0.8
                    }
                };
                MapControl.Markers.Add(route);

                // C. Calcular el punto medio (promedio de Lat y Lng) para ubicar el texto
                double midLat = (_rightClickPosition.Lat + dock.Position.Lat) / 2.0;
                double midLng = (_rightClickPosition.Lng + dock.Position.Lng) / 2.0;
                var midPoint = new PointLatLng(midLat, midLng);

                // D. Crear la etiqueta visual con la distancia
                // Nota: Asumo que dock.Distance es numérico. Agrega "m" o "km" según devuelva tu API.
                var distanceText = new TextBlock {
                    Text = dock.Distance.ToString(),
                    Foreground = SystemColors.InfoTextBrush,
                    FontFamily = new FontFamily("Segoe UI"),
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold
                };

                var distanceBorder = new Border {
                    Child = distanceText,
                    Background = SystemColors.InfoBrush, // Fondo clásico amarillo pálido
                    BorderBrush = SystemColors.WindowFrameBrush,
                    BorderThickness = new Thickness(1),
                    Padding = new Thickness(4, 2, 4, 2),
                    CornerRadius = new CornerRadius(2)
                };

                // Sombrear el cartel para que resalte sobre el mapa
                distanceBorder.Effect = new System.Windows.Media.Effects.DropShadowEffect {
                    BlurRadius = 3,
                    ShadowDepth = 1,
                    Opacity = 0.5,
                    Direction = 315
                };

                var labelMarker = new GMapMarker(midPoint) {
                    Shape = distanceBorder,
                    // Un pequeño offset negativo para que el texto quede centrado sobre la línea
                    Offset = new System.Windows.Point(-20, -10),
                    ZIndex = 50
                };

                MapControl.Markers.Add(labelMarker);
            }

            Log($"Se trazaron rutas a los {nearestDocks.Count} muelles más cercanos.");
        }
    }



}