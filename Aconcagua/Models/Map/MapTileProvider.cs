using GMap.NET;
using GMap.NET.MapProviders;
using GMap.NET.Projections;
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

    public class CustomTileUrlProvider : GMapProvider {
        private readonly string _urlTemplate;
        private static readonly Guid ProviderId = new Guid("4A7E94E5-45C0-461B-943D-4A92A3D2F38C");

        public override Guid Id => ProviderId;
        public override string Name { get; }
        public override GMapProvider[] Overlays { get; }
        public override PureProjection Projection { get; }

        public CustomTileUrlProvider(string name, string urlTemplate, int minZoom = 1, int maxZoom = 20) {
            Name = name;
            _urlTemplate = urlTemplate;
            Projection = MercatorProjection.Instance;
            Overlays = new GMapProvider[] { this };

            MinZoom = minZoom;
            MaxZoom = maxZoom;
        }

        public override PureImage GetTileImage(GPoint pos, int zoom) {
            string url = MakeTileImageUrl(pos, zoom);
            return GetTileImageUsingHttp(url);
        }

        private string MakeTileImageUrl(GPoint pos, int zoom) {
            return _urlTemplate
                .Replace("{z}", zoom.ToString())
                .Replace("{x}", pos.X.ToString())
                .Replace("{y}", pos.Y.ToString());
        }
    }
}
