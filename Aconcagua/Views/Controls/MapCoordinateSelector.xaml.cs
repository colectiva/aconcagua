using GMap.NET;
using GMap.NET.MapProviders;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aconcagua.Views.Controls {
    public partial class MapCoordinateSelector : UserControl {
        private bool _isUpdatingMapFromProperty;

        #region Dependency Properties

        public static readonly DependencyProperty SelectedLatitudeProperty =
            DependencyProperty.Register(
                nameof(SelectedLatitude),
                typeof(double),
                typeof(MapCoordinateSelector),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnCoordinateChanged));

        public static readonly DependencyProperty SelectedLongitudeProperty =
            DependencyProperty.Register(
                nameof(SelectedLongitude),
                typeof(double),
                typeof(MapCoordinateSelector),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnCoordinateChanged));

        public double SelectedLatitude {
            get => (double)GetValue(SelectedLatitudeProperty);
            set => SetValue(SelectedLatitudeProperty, value);
        }

        public double SelectedLongitude {
            get => (double)GetValue(SelectedLongitudeProperty);
            set => SetValue(SelectedLongitudeProperty, value);
        }

        #endregion

        public MapCoordinateSelector() {
            InitializeComponent();
        }

        private void MapControl_Loaded(object sender, RoutedEventArgs e) {
            if (DesignerProperties.GetIsInDesignMode(this)) {
                return;
            }

            if (MapCn == null) return; 
            _isUpdatingMapFromProperty = true;
            MapCn.Manager.Mode = AccessMode.ServerAndCache;

            MapCn.MapProvider = GMapProviders.BingSatelliteMap;
            // MapCn.CenterPosition = new PointLatLng(-34.385424, -58.561434);
            MapCn.ShowCenter = false;
            MapCn.InvertedMouseWheelZooming = false;
            MapCn.MinZoom = 2;
            MapCn.MaxZoom = 18;
            MapCn.Zoom = 16;
            MapCn.CanDragMap = true;
            MapCn.DragButton = MouseButton.Left;
            MapCn.IgnoreMarkerOnMouseWheel = true;
            MapCn.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;
            _isUpdatingMapFromProperty = false;
            if (SelectedLatitude != 0 || SelectedLongitude != 0) {
                SetMapPosition(SelectedLatitude, SelectedLongitude);
            } else {
                SetMapPosition(-34.385424, -58.561434);
            }
        }

        private void MapControl_OnMapExtentChanged() {
            if (_isUpdatingMapFromProperty) return;
            var center = MapCn.Position;
            SelectedLatitude = center.Lat;
            SelectedLongitude = center.Lng;
        }

        private static void OnCoordinateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is MapCoordinateSelector control && control.MapCn != null) {
                control.SetMapPosition(control.SelectedLatitude, control.SelectedLongitude);
                control.MapCn.Position = new PointLatLng(control.SelectedLatitude, control.SelectedLongitude);
            }
            
        }

        private void SetMapPosition(double lat, double lng) {
            if (lat == 0 && lng == 0) return;

            _isUpdatingMapFromProperty = true;
            MapCn.Position = new PointLatLng(lat, lng);
            MapCn.CenterPosition = new PointLatLng(lat, lng);
            _isUpdatingMapFromProperty = false;
        }

        private void MapControl_OnPositionChanged(PointLatLng center) {
            if (_isUpdatingMapFromProperty) return;
            // var center = MapControl.Position;
            SelectedLatitude = center.Lat;
            SelectedLongitude = center.Lng;
        }
    }
}