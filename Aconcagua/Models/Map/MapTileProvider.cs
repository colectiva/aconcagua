using GMap.NET.MapProviders;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Models.Map {
    public class MapTileProvider {

        public string Name { get; set; }
        public GMapProvider Provider { get; set; }

        public MapTileProvider(string name, GMapProvider provider) {
            this.Name = name;
            this.Provider = provider;
        }

    }
}
