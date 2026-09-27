using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Views.Tide.Panels;
using System;
using System.Collections.Generic;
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
    /// Interaction logic for NetworkStationMarker.xaml
    /// </summary>
    public partial class NetworkStationMarker : UserControl {
        public NetworkStation StationData { get; private set; }

        public NetworkStationMarker(NetworkStation station) {
            InitializeComponent();
            StationData = station;
            TxtName.Text = station.Name;
            this.MenuTitle.Header = station.Name;
            this.MenuId.Header = $"Id: {station.Id}";
        }

        private void MenuShowTidePanel_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                var panel = new TideChartPanel(StationData);
                window.ShowPanelR1(panel);
            }
        }
    }
}
