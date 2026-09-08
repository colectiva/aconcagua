using Aconcagua.Core.Geo;
using Aconcagua.Models.Map;
using Aconcagua.Views.Shared.Map.Impl;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using System.Windows.Media;

namespace Aconcagua.Views.Shared.Map {
    public interface PointLocalManager {
        int Capacity { get; set; }
        bool CreationMode { get; set; }
        Distance MapDistance { get; set; }
        Dictionary<long, ManageablePoint> Points { get; set; }
        ManageablePoint? Selected { get; set; }

        event EventHandler<int>? OnCapacityChanged;
        event EventHandler<bool>? OnCreationModeStateChanged;
        event EventHandler<ManageablePoint?> OnSelectionChanged;

        ManageablePoint? AddOrUpdate(Point downloaded);
        void Clear();
        Task ClearLocalData();
        Task CreatePoint(PointLatLng position);
        Task CreatePoint__Online(PointLatLng position);
        Task DeletePoint(ManageablePoint mp);
        Task DownloadPoints();
        GMapMarker DrawMarker(Point data);
        GMapRoute DrawRoute(Point origin, CommonPoint target, SolidColorBrush color);
        ManageablePoint? FindPointInMemory(long id);
        bool NeedsUpdate(Point data, Point stored);
        (
            List<(ManageablePoint Origin, ManageableNavigable Edge)> Navigables, 
            List<(ManageablePoint Origin, ManageableWalkable Edge)> Walkables
            ) GetIncomingEdges(long targetId);


    }
}