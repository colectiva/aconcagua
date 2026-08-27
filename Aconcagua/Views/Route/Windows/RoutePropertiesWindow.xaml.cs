using System.Windows;

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RoutePropertiesWindow.xaml
    /// </summary>
    public partial class RoutePropertiesWindow : Window {
        public RoutePropertiesWindow(Models.Classic.Route data) {
            InitializeComponent();
            this.propertiesView.Load(data);
        }
    }
}
