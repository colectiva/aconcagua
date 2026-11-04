using Aconcagua.Core.App;
using Aconcagua.Views.Controls;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aconcagua.Services.Map.Impl {
    public class MapServiceImpl : MapService {

        private ShareHelper sh = new ShareHelper();

        public GMapControl Map { get; private set; }

        public PointLatLng RightClick { get; private set; }

        private PointLatLng? _dblClick = null;
        public PointLatLng? DoubleClick {
            get { return _dblClick; }
            set {
                _dblClick = value;
                OnDoubleClick?.Invoke(this, value);
            }
        }
        public event EventHandler<PointLatLng?>? OnDoubleClick;


        public event MouseEventHandler? MouseMove;
        public event KeyEventHandler? PreviewKeyDown;
        public event MapZoomChanged? MapZoomChanged;
        public event Action<PointLatLng>? PositionChanged;
        public event MouseButtonEventHandler? PreviewMouseLeftButtonUp;
        public event MouseButtonEventHandler? PreviewMouseRightButtonUp;

        public MapServiceImpl() {
        }

        public void Init(GMapControl mapControl) {
            Map = mapControl;

            Map.Manager.Mode = AccessMode.ServerAndCache;
            GMapProvider.WebProxy = null;

            Map.MapProvider = GMapProviders.BingSatelliteMap;
            Map.CenterPosition = new PointLatLng(-34.385424, -58.561434);
            Map.ShowCenter = false;
            Map.InvertedMouseWheelZooming = false;
            Map.MinZoom = 10;
            Map.MaxZoom = 18;
            Map.Zoom = 15;
            Map.CanDragMap = true;
            Map.DragButton = MouseButton.Left;
            Map.IgnoreMarkerOnMouseWheel = true;
            Map.MouseWheelZoomType = MouseWheelZoomType.MousePositionAndCenter;

            Map.ContextMenuOpening += Map_ContextMenuOpening;
            Map.OnMapZoomChanged += Map_OnMapZoomChanged;
            Map.OnMapZoomChanged += Map_OnMapZoomChanged1;
            Map.OnPositionChanged += point => PositionChanged?.Invoke(point);

            Map.MouseDoubleClick += Map_MouseDoubleClick;
            Map.MouseMove += Map_MouseMove;
            Map.PreviewKeyDown += Map_PreviewKeyDown;
            Map.PreviewMouseLeftButtonUp += Map_PreviewMouseLeftButtonUp;
            Map.PreviewMouseRightButtonUp += Map_PreviewMouseRightButtonUp;
        }

        private void Map_PreviewMouseRightButtonUp(object sender, MouseButtonEventArgs e) {
            PreviewMouseRightButtonUp?.Invoke(sender, e);
        }

        private void Map_PreviewMouseLeftButtonUp(object sender, MouseButtonEventArgs e) {
            PreviewMouseLeftButtonUp?.Invoke(sender, e);
        }

        private void Map_OnMapZoomChanged1() {
            MapZoomChanged?.Invoke();
        }

        private void Map_PreviewKeyDown(object sender, KeyEventArgs e) {
            this.PreviewKeyDown?.Invoke(this, e);
        }

        private void Map_MouseMove(object sender, MouseEventArgs e) {
            this.MouseMove?.Invoke(this, e);
        }

        private void Map_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
            var mousePosition = Mouse.GetPosition(Map);
            var position = Map.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);
            this.DoubleClick = position;
        }

        private void Map_OnMapZoomChanged() {
            bool showLabels = Map.Zoom >= 14;
            foreach (var marker in Map.Markers) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.LabelBorder.Visibility = showLabels ? Visibility.Visible : Visibility.Collapsed;
                }
            }
        }

        public void CopyCoords__GoogleMapStyle() {
            sh.Copy(Culture.coordsToGoogleMapString(RightClick));
        }
        public void CopyCoords__HumanStyle() {
            sh.Copy(Culture.prettyPrintCoords(RightClick));
        }
        public void CopyLatitude() {
            sh.Copy(Culture.prettyPrintLat(RightClick));
        }
        public void CopyLongitude() {
            sh.Copy(Culture.prettyPrintLng(RightClick));
        }

        private void Map_ContextMenuOpening(object sender, ContextMenuEventArgs e) {
            var mousePosition = Mouse.GetPosition(Map);
            RightClick = Map.FromLocalToLatLng((int)mousePosition.X, (int)mousePosition.Y);
        }
    }
}
