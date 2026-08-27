using Aconcagua.Core.App;
using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;
using System.Windows.Input;

namespace Aconcagua.Services.Map.Impl {
    public class MapServiceImpl : MapService {

        private ShareHelper sh = new ShareHelper();

        public GMapControl Map { get; private set; }
        public PointLatLng RightClick { get; private set; }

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
