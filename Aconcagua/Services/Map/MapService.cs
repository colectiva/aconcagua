using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Map {
    public interface MapService {

        public GMapControl Map { get; }

        void Init(GMapControl map);

    }
}
