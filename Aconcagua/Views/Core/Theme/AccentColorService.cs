using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Media;

namespace Aconcagua.Views.Core.Theme {
    public static class AccentColorService {
        public static event EventHandler? AccentColorChanged;

        public static Color AccentColor { get; private set; }

        public static Color AccentLightColor =>
            Blend(AccentColor, Colors.White, 0.75);

        public static Color PanelBackground =>
            Blend(AccentColor, Colors.White, 0.92);

        public static Color AccentVeryLightColor =>
            Blend(AccentColor, Colors.White, 0.92);

        public static Color OnAccentColor => GetContrastColor(AccentColor);

        private static Color GetContrastColor(Color color) {
            double r = color.R / 255.0;
            double g = color.G / 255.0;
            double b = color.B / 255.0;

            r = r <= 0.03928 ? r / 12.92 : Math.Pow((r + 0.055) / 1.055, 2.4);
            g = g <= 0.03928 ? g / 12.92 : Math.Pow((g + 0.055) / 1.055, 2.4);
            b = b <= 0.03928 ? b / 12.92 : Math.Pow((b + 0.055) / 1.055, 2.4);

            double luminance =
                0.2126 * r +
                0.7152 * g +
                0.0722 * b;

            return luminance > 0.179
                ? Colors.Black
                : Colors.White;
        }

        static AccentColorService() {
            LoadAccentColor();

            SystemEvents.UserPreferenceChanged += (_, e) => {
                if (e.Category == UserPreferenceCategory.Color) {
                    LoadAccentColor();
                }
            };
        }

        private static void LoadAccentColor() {
            Color newColor = SystemParameters.WindowGlassColor;

            if (newColor == AccentColor)
                return;

            AccentColor = newColor;

            AccentColorChanged?.Invoke(null, EventArgs.Empty);
        }

        private static Color Blend(Color color, Color target, double amount) {
            byte r = (byte)(color.R + (target.R - color.R) * amount);
            byte g = (byte)(color.G + (target.G - color.G) * amount);
            byte b = (byte)(color.B + (target.B - color.B) * amount);

            return Color.FromRgb(r, g, b);
        }
    }
}
