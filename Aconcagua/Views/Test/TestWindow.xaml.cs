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
            MyPositionControl.DecimalValue = -34.4258;
        }

        private void BtnCheck_Click(object sender, RoutedEventArgs e) {
            // Muestra en pantalla el double interno actual
            TxtResult.Text = $"Value: {MyPositionControl.DecimalValue?.ToString() ?? "null"}";
        }
    }
}
