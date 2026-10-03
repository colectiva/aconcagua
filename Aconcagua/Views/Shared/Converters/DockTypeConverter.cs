using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace Aconcagua.Views.Shared.Converters {

    public class DockTypeConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value switch {
                DockType.REFERENCE => "Zona de referencia",
                DockType.PUBLIC => "Público",
                DockType.PRIVATE => "Privado",
                DockType.COMMUNITY => "Vecinal",
                DockType.BUSINESS => "Comercial",
                _ => ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class DockTypeColorConverter : IValueConverter {
        private static readonly BrushConverter Converter = new();

        private static Brush ColorFromHex(string hex) =>
            (Brush)Converter.ConvertFromString(hex)!;


        public static Brush ConvertType(DockType value) {
            return value switch {
                DockType.REFERENCE => ColorFromHex("#607d8b"),
                DockType.PUBLIC => ColorFromHex("#2196f3"),
                DockType.PRIVATE => ColorFromHex("#f44336"),
                DockType.COMMUNITY => ColorFromHex("#3f51b5"),
                DockType.BUSINESS => ColorFromHex("#ff5722"),
                _ => ColorFromHex("#795548")
            };
        }

        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            if(value is DockType dockType) {
                return ConvertType(dockType);
            } return ColorFromHex("#795548");
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
}
