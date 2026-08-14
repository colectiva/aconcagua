using GMap.NET;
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

        private bool _isUpdatingFromCoordinate;

        #region Dependency Properties

        public static readonly DependencyProperty CoordinateProperty =
            DependencyProperty.Register(
                nameof(Coordinate),
                typeof(PointLatLng?),
                typeof(PositionControl),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnCoordinateChanged));

        public static readonly DependencyProperty SelectedLatitudeProperty =
            DependencyProperty.Register(
                nameof(SelectedLatitude),
                typeof(double),
                typeof(PositionControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSubCoordinateChanged));

        public static readonly DependencyProperty SelectedLongitudeProperty =
            DependencyProperty.Register(
                nameof(SelectedLongitude),
                typeof(double),
                typeof(PositionControl),
                new FrameworkPropertyMetadata(0.0, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault, OnSubCoordinateChanged));

        public PointLatLng? Coordinate {
            get => (PointLatLng?)GetValue(CoordinateProperty);
            set => SetValue(CoordinateProperty, value);
        }

        public double SelectedLatitude {
            get => (double)GetValue(SelectedLatitudeProperty);
            set => SetValue(SelectedLatitudeProperty, value);
        }

        public double SelectedLongitude {
            get => (double)GetValue(SelectedLongitudeProperty);
            set => SetValue(SelectedLongitudeProperty, value);
        }

        #endregion

        public PositionControl() {
            InitializeComponent();
        }

        private static void OnCoordinateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            var control = (PositionControl)d;
            if (control._isUpdatingFromCoordinate) return;

            control._isUpdatingFromCoordinate = true;
            if (e.NewValue is PointLatLng point) {
                control.SelectedLatitude = point.Lat;
                control.SelectedLongitude = point.Lng;
            } else {
                control.SelectedLatitude = 0.0;
                control.SelectedLongitude = 0.0;
            }
            control._isUpdatingFromCoordinate = false;
        }

        private static void OnSubCoordinateChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            var control = (PositionControl)d;
            if (control._isUpdatingFromCoordinate) return;

            control._isUpdatingFromCoordinate = true;
            control.Coordinate = new PointLatLng(control.SelectedLatitude, control.SelectedLongitude);
            control._isUpdatingFromCoordinate = false;
        }

    }
    public class PointLatLngToDoubleConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            if (value is PointLatLng point) {
                var param = parameter?.ToString();
                if (param == "Lat") return point.Lat;
                if (param == "Lng") return point.Lng;
            }
            return 0.0;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture) {
            return Binding.DoNothing;
        }
    }
}
