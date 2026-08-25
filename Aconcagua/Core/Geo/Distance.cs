using Aconcagua.Core.App;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Core.Geo {
    public class Distance {

        private double? _km { get; set; }

        public Distance(double? km) {
            this._km = km;
        }

        public Distance(string? distance) {
            if (distance == null) {
                this._km = null;
                return;
            }
            this._km = Culture.from(distance);
        }

        public double? Meters { get { return _km * 1000; } }
        public double? Kilometers { get { return _km; } }

        public override string ToString() {
            if (_km == null) return "N/A";
            if (_km < 1) {
                return $"{Double.Round(this.Meters.Value, 2)} m";
            } else {
                return $"{Double.Round(this.Kilometers.Value, 2)} km";
            }
        }


    }
}
