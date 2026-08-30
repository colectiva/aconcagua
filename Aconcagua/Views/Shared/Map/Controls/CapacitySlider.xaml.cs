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

namespace Aconcagua.Views.Shared.Map.Controls {
    public partial class CapacitySlider : UserControl {
        public int Value {
            get { return (int)MainSlider.Value; }
            set { 
                MainSlider.Value = value;
                ValueChanged?.Invoke(this, value);
            }
        }

        public event EventHandler<int>? ValueChanged;

        public CapacitySlider() {
            InitializeComponent();
            MainSlider.Value = 0;
        }

        private void MainSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e) {
            if (DescLabel == null) return;
            int val = (int)e.NewValue;
            this.Value = val;
            DescLabel.Text = GetDescription(val);
        }

        private string GetDescription(int value) {
            return value switch {
                0 => "Ninguna",
                10 => "Canoas",
                20 => "Lanchas",
                30 => "Motos acuáticas",
                40 => "Botes",
                50 => "Lanchas colectivas",
                60 => "Catamarán",
                70 => "Gran Catamarán",
                80 => "Barco de carga",
                90 => "Barco de carga grande",
                100 => "Barcos de contenedores",
                _ => ""
            };
        }
    }
}
