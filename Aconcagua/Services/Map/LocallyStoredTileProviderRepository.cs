using Aconcagua.Models.Map;
using GMap.NET.MapProviders;

namespace Aconcagua.Services.Map {
    public class LocallyStoredTileProviderRepository {
        public List<MapTileProvider> Data { get; private set; } = [
            new("Bing", GMapProviders.BingSatelliteMap),
            new("Google", GMapProviders.GoogleSatelliteMap)
        ];
        public LocallyStoredTileProviderRepository() { }
    }
}
