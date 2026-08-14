using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;

namespace Aconcagua.Helpers {
    public class Culture {

        public static readonly Culture Default = new Culture();

        public Culture() { }

        public static double from(string n) {
            return Double.Parse(n, CultureInfo.InvariantCulture);
        }

    }
}
