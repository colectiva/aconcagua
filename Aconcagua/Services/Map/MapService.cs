using GMap.NET;
using GMap.NET.WindowsPresentation;
using System.Windows.Input;

namespace Aconcagua.Services.Map {
    public interface MapService {
        public GMapControl Map { get; }
        public PointLatLng RightClick { get; }

        public PointLatLng? DoubleClick { get; set; }
        public event EventHandler<PointLatLng?>? OnDoubleClick;
        event MouseEventHandler? MouseMove;
        void Init(GMapControl map);
        void CopyCoords__GoogleMapStyle();
        void CopyCoords__HumanStyle();
        void CopyLatitude();
        void CopyLongitude();

    }
}
