using Aconcagua.Services;
using Aconcagua.Views.Dock;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Controls {
    /// <summary>
    /// Interaction logic for DockMarker.xaml
    /// </summary>
    public partial class DockMarker : UserControl {

        public Models.Dock DockData { get; private set; }

        // Evento personalizado que se dispara al hacer clic
        public event EventHandler<Models.Dock> OnEditRequested;
        public event EventHandler<Models.Dock> OnDeleteRequested;

        private readonly IDockService _dockService;

        public DockMarker(Models.Dock dock, IDockService dockService) {
            InitializeComponent();
            _dockService = dockService;
            DockData = dock;
            TxtName.Text = dock.Name;
            MenuId.Header = $"Id: {dock.Id}";
            MenuTitle.Header = dock.Name;
        }

        private void UserControl_MouseEnter(object sender, MouseEventArgs e) {
            //var sb = (Storyboard)FindResource("ExpandAnimation");
            //sb.Begin();
        }

        private void UserControl_MouseLeave(object sender, MouseEventArgs e) {
            //var sb = (Storyboard)FindResource("CollapseAnimation");
            //sb.Begin();
        }

        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e) {
            // Disparar evento de edición si se hace clic con el botón izquierdo
            if (e.LeftButton == MouseButtonState.Pressed) {
                // OnEditRequested?.Invoke(this, DockData);
            }
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e) {
            /** Window parentWindow = Window.GetWindow(this);
            var editWindow = new DockEditWindow(DockData, _dockService) {
                Owner = parentWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }; **/
            OnEditRequested?.Invoke(this, DockData);
        }

        private void MenuDelete_Click(object sender, RoutedEventArgs e) {
            OnDeleteRequested?.Invoke(this, DockData);
        }
    }
}
