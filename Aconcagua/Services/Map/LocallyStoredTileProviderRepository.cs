using Aconcagua.Models.Api;
using Aconcagua.Models.Map;
using GMap.NET.MapProviders;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Aconcagua.Services.Map {
    public class LocallyStoredTileProviderRepository {

        public List<MapTileProvider> Data { get; private set; } = [
            new("Bing", GMapProviders.BingSatelliteMap),
            new("Google", GMapProviders.GoogleSatelliteMap)
        ];

        public LocallyStoredTileProviderRepository() { }

        


    }
}
