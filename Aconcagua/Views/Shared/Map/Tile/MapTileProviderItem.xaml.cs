using Aconcagua.Models.Map;
using GMap.NET;
using GMap.NET.WindowsPresentation;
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
    /// Interaction logic for MapTileProviderItem.xaml
    /// </summary>
    public partial class MapTileProviderItem : UserControl {
        public MapTileProviderItem() {
            InitializeComponent();
            Loaded += OnLoaded;
        }

        private void OnLoaded(object sender, RoutedEventArgs e) {
            if (DataContext is not MapTileProvider provider)
                return;
            if(Window.GetWindow(this) is MainWindow window) {
                ItemMapControl.MapProvider = provider.Provider;
                ItemMapControl.Position = window.MapControl.Position;
                ItemMapControl.Zoom = window.MapControl.Zoom;
                window.MapControl.OnPositionChanged += (e) => {
                    ItemMapControl.Position = window.MapControl.Position;
                    ItemMapControl.Zoom = window.MapControl.Zoom;
                };
            }
        }
    }
}
