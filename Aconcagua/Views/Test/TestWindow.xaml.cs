using GMap.NET;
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

namespace Aconcagua.Views.Test {
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window {
        public TestWindow() {
            InitializeComponent();

            // Asignar una coordenada inicial de prueba (Ej: Tigre, Buenos Aires)
            //MyPositionControl.DecimalValue = -34.4258;
        }

        // Asigna Tigre como coordenada por defecto
        private void BtnSetTigre_Click(object sender, RoutedEventArgs e) {
            MyPositionControl.Coordinate = new PointLatLng(-34.4258, -58.5796);
            UpdateResultText();
        }

        // Asigna el Obelisco como coordenada por defecto
        private void BtnSetObelisco_Click(object sender, RoutedEventArgs e) {
            MyPositionControl.Coordinate = new PointLatLng(-34.6037, -58.3816);
            UpdateResultText();
        }

        // Lee la coordenada actual almacenada en el control
        private void BtnCheck_Click(object sender, RoutedEventArgs e) {
            UpdateResultText();
        }

        private void UpdateResultText() {
            if (MyPositionControl.Coordinate.HasValue) {
                var pos = MyPositionControl.Coordinate.Value;
                TxtResult.Text = $"Lat: {pos.Lat:F6} | Lng: {pos.Lng:F6}";
            } else {
                TxtResult.Text = "Coordenada: null";
            }
        }
    }
}
