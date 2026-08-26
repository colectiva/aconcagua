using Aconcagua.Models.Map;
using Aconcagua.Services.Map;
using GMap.NET.MapProviders;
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

namespace Aconcagua.Views.Shared.Map.Tile {
    /// <summary>
    /// Interaction logic for MapTileProviderList.xaml
    /// </summary>
    public partial class MapTileProviderList : UserControl {
        public event EventHandler<GMapProvider>? ProviderChanged;

        public MapTileProviderList() {
            InitializeComponent();

            var repository = new LocallyStoredTileProviderRepository();

            ListBox.ItemsSource = repository.Data;
        }

        private void ListBox_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            if (ListBox.SelectedItem is not MapTileProvider provider)
                return;

            ProviderChanged?.Invoke(this, provider.Provider);
        }
    }

}
