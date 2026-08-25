using GMap.NET;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Models.Map {
    public class PolygonModel {
        public string Id { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public List<PointLatLng> Points { get; set; } = new();
        public bool IsVisible { get; set; } = true;
    }
}
