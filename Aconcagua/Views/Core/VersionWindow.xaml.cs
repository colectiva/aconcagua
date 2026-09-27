using System;
using System.Collections.Generic;
using System.Reflection;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.App {
    /// <summary>
    /// Interaction logic for VersionWindow.xaml
    /// </summary>
    public partial class VersionWindow : Window {
        public VersionWindow() {
            InitializeComponent();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            VersionText.Text = $"Versión {version.Major}.{version.Minor}.{version.Build} Dulce de Leche";
        }

        private void AcceptBtn_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }

        private void BarraTitulo_MouseLeftButtonDown(object sender, System.Windows.Input.MouseButtonEventArgs e) {
            if (e.ButtonState == System.Windows.Input.MouseButtonState.Pressed)
                DragMove();
        }

        private void Cerrar_Click(object sender, System.Windows.RoutedEventArgs e) {
            Close();
        }
    }
}
