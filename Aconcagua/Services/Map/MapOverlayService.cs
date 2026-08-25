using GMap.NET;

namespace Aconcagua.Services.Map {
    public interface MapOverlayService {
        IEnumerable<string> ActiveGroups { get; }

        event EventHandler? OnGroupsChanged;

        void ClearAll();
        void ClearGroup(string groupId);
        void DrawRouteWithDistance(string groupId, PointLatLng origin, PointLatLng destination, string distanceText);
    }
}