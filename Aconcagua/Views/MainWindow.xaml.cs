using Aconcagua.Models;
using Aconcagua.Services;
using Aconcagua.Views;
using Aconcagua.Views.Controls;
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

        public MainWindow(IDockService dockService) {
            InitializeComponent();
            _dockService = dockService;
        }

        private void OpenLoginModal() {
            var loginWindow = App.ServiceProvider.GetRequiredService<LoginWindow>();
            loginWindow.Owner = this; 

            bool? result = loginWindow.ShowDialog();

            if (result == true) {
                MessageBox.Show("Sesión iniciada.", "Éxito");
            }
        }

        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
            ConfigureMap();
            OpenLoginModal();

            var docks = await _dockService.GetDocksAsync();
            if (docks.Count == 0) return;
            MapControl.Position = docks[0].Position;

            foreach (var dock in docks) {
                AddMarkerToMap(dock);
            }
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
            OpenStreetMapProvider.UserAgent = "MiClienteDocksWPF/1.0";
            OpenStreetMapProvider.Instance.RefererUrl = "http://localhost/";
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

        private void AddMarkerToMap(Models.Dock dock) {
            var markerControl = new DockMarker(dock);

            markerControl.OnEditRequested += (s, selectedDock) => {
                MessageBox.Show($"Editar dock: {selectedDock.Name} (ID: {selectedDock.Id})", "PENDIENTE");
            };

            var marker = new GMapMarker(dock.Position) {
                Shape = markerControl,
                Offset = new System.Windows.Point(-6, -6)
            };

            MapControl.Markers.Add(marker);
        }

    }




}