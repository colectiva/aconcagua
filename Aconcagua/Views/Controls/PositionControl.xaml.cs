using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Controls {
    /// <summary>
    /// Interaction logic for PositionControl.xaml
    /// </summary>
    public partial class PositionControl : UserControl {
        public static readonly DependencyProperty DecimalValueProperty =
            DependencyProperty.Register(nameof(DecimalValue), typeof(double?), typeof(PositionControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnDecimalValueChanged));

        public double? DecimalValue {
            get => (double?)GetValue(DecimalValueProperty);
            set => SetValue(DecimalValueProperty, value);
        }

        public PositionControl() {
            InitializeComponent();
            DataObject.AddPastingHandler(TxtDms, TxtDms_Pasting);
            UpdateTextFromDecimal();
        }

        private static void OnDecimalValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is PositionControl control && !control.TxtDms.IsFocused) {
                control.UpdateTextFromDecimal();
            }
        }

        private void UpdateTextFromDecimal() {
            if (!DecimalValue.HasValue) {
                TxtDms.Text = "00°00'00.00\" N";
                return;
            }

            double val = DecimalValue.Value;
            char cardinal = val < 0 ? 'S' : 'N';
            val = Math.Abs(val);

            int degrees = (int)Math.Floor(val);
            double remainderMinutes = (val - degrees) * 60;
            int minutes = (int)Math.Floor(remainderMinutes);
            double seconds = (remainderMinutes - minutes) * 60;

            TxtDms.Text = string.Format(CultureInfo.InvariantCulture, "{0:00}°{1:00}'{2:00.00}\" {3}",
                degrees, minutes, seconds, cardinal);
        }

        private void UpdateDecimalFromText() {
            string text = TxtDms.Text.Trim();
            var match = Regex.Match(text, @"^(\d{1,2})°(\d{1,2})'(\d{1,2}(?:\.\d{1,2})?)\""\s*([NSns])$");

            if (match.Success) {
                int deg = int.Parse(match.Groups[1].Value);
                int min = int.Parse(match.Groups[2].Value);
                double sec = double.Parse(match.Groups[3].Value, CultureInfo.InvariantCulture);
                char cardinal = char.ToUpper(match.Groups[4].Value[0]);

                if (min < 60 && sec < 60 && deg <= 90) {
                    double decimalVal = deg + (min / 60.0) + (sec / 3600.0);
                    if (cardinal == 'S') decimalVal = -decimalVal;

                    DecimalValue = decimalVal;
                    return;
                }
            }

            UpdateTextFromDecimal();
        }

        private void TxtDms_PreviewTextInput(object sender, TextCompositionEventArgs e) {
            if (!Regex.IsMatch(e.Text, @"^[0-9\.\'\°\""\sNSns]$")) {
                e.Handled = true;
            }
        }

        private void TxtDms_PreviewKeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Enter) {
                UpdateDecimalFromText();
                Keyboard.ClearFocus();
            }
        }

        private void TxtDms_LostFocus(object sender, RoutedEventArgs e) {
            UpdateDecimalFromText();
        }

        private void TxtDms_GotFocus(object sender, RoutedEventArgs e) {
            TxtDms.SelectAll();
        }

        private void TxtDms_Pasting(object sender, DataObjectPastingEventArgs e) {
            if (!e.DataObject.GetDataPresent(DataFormats.Text)) {
                e.CancelCommand();
            }
        }
    }
}
