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
using System.Windows.Shapes;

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
