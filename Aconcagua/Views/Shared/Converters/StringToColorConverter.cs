using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Data;
using System.Windows.Media;

namespace Aconcagua.Views.Shared.Converters {
    public class StringToColorConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            string text = value as string;
            if (string.IsNullOrEmpty(text)) return Brushes.Gray;

            int hash = text.GetHashCode();

            byte r = (byte)(((hash & 0xFF0000) >> 16) * 0.7);
            byte g = (byte)(((hash & 0x00FF00) >> 8) * 0.7);
            byte b = (byte)((hash & 0x0000FF) * 0.7);

            return new SolidColorBrush(Color.FromRgb(r, g, b));
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            throw new NotImplementedException();
        }
    }
}
