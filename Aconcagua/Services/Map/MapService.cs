using GMap.NET;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Map {
    public interface MapService {

        public GMapControl Map { get; }
        public PointLatLng RightClick { get; }

        void Init(GMapControl map);

        void CopyCoords__GoogleMapStyle();
        void CopyCoords__HumanStyle();
        void CopyLatitude();
        void CopyLongitude();

    }
}
