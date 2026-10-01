using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Views.Branch.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Tide.Controls {
    /// <summary>
    /// Interaction logic for NetworkStationSelector.xaml
    /// </summary>
    public partial class NetworkStationSelector : UserControl, INotifyPropertyChanged {
        public static readonly DependencyProperty SelectedStationProperty =
           DependencyProperty.Register(
               nameof(SelectedStation),
               typeof(NetworkStation),
               typeof(NetworkStationSelector),
               new PropertyMetadata(null, SelectedStationChanged));

        public NetworkStation SelectedStation {
            get => (NetworkStation)GetValue(SelectedStationProperty);
            set => SetValue(SelectedStationProperty, value);
        }

        public string SelectedStationText =>
            SelectedStation == null
                ? "Ninguna estación seleccionada"
                : SelectedStation.Name;

        public string ButtonText =>
            SelectedStation == null
                ? "Seleccionar"
                : "Cambiar";

        public NetworkStationSelector() {
            InitializeComponent();
        }

        private static void SelectedStationChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {
            var control = (NetworkStationSelector)d;

            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(SelectedStationText)));

            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(ButtonText)));
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e) {
            var window = new NetworkStationSelectorWindow(SelectedStation) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (window.ShowDialog() == true) {
                SelectedStation = window.SelectedStation;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
