using GMap.NET;
using System.Collections.Generic;

namespace Aconcagua.Services.Map {
    public interface MapOverlayService {
        IEnumerable<string> ActiveGroups { get; }
        event EventHandler? OnGroupsChanged;
        void ClearAll();
        void ClearGroup(string groupId);
        void DrawRoute(string groupId, IReadOnlyList<PointLatLng> points);
        void DrawCurvedRouteFallback(string groupId, PointLatLng origin, PointLatLng destination);
        void DrawRouteWithDistance(string groupId, PointLatLng origin, PointLatLng destination, string distanceText);
    }
}