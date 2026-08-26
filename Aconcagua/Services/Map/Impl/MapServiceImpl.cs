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

        public GMapControl Map { get; private set; }

        public MapServiceImpl() { }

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


        }

    }
}
