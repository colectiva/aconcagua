using GMap.NET;
using System.Globalization;

namespace Aconcagua.Core.App {
    public class Culture {

        public static readonly Culture Default = new Culture();

        public Culture() { }

        public static double from(string n) {
            return Double.Parse(n, CultureInfo.InvariantCulture);
        }

        public static string coordsToGoogleMapString(PointLatLng position) {
            return string.Create(CultureInfo.InvariantCulture, $"{position.Lat:F6},{position.Lng:F6}");
        }

        public static string prettyPrintLat(double lat) {
            char dir = lat >= 0 ? 'N' : 'S';
            double a = Math.Abs(lat);
            int g = (int)a;
            double rg = (a - g) * 60;
            int m = (int)rg;
            double s = (rg - m) * 60; 
            return string.Create(CultureInfo.InvariantCulture, $"{g}° {m}' {s:F2}\" {dir}");
        }

        public static string prettyPrintLat(PointLatLng position) {
            return prettyPrintLat(position.Lat);
        }

        public static string prettyPrintLng(double lng) {
            char dir = lng >= 0 ? 'E' : 'W';
            double a = Math.Abs(lng);
            int g = (int)a;
            double rg = (a - g) * 60;
            int m = (int)rg;
            double s = (rg - m) * 60;
            return string.Create(CultureInfo.InvariantCulture, $"{g}° {m}' {s:F2}\" {dir}");
        }

        public static string prettyPrintLng(PointLatLng position) {
            return prettyPrintLng(position.Lng);
        }

        public static string prettyPrintCoords(PointLatLng position) {
            return $"{prettyPrintLat(position.Lat)} {prettyPrintLng(position.Lng)}";
        }


    }
}
