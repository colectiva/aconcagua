using Aconcagua.Models.Classic;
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

namespace Aconcagua.Views.Branch.Controls {
    /// <summary>
    /// Interaction logic for RouteStatusBadge.xaml
    /// </summary>
    public partial class RouteStatusBadge : UserControl {
        public RouteStatusBadge() {
            InitializeComponent();
        }

        public RouteStatus Status {
            get => (RouteStatus)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(
                nameof(Status),
                typeof(RouteStatus),
                typeof(RouteStatusBadge),
                new PropertyMetadata(RouteStatus.UNKNOWN));
    }
}
