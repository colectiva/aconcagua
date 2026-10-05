using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Via.Controls {
    /// 
    /// Interaction logic for ViaSelector.xaml
    /// 
    public partial class ViaSelector : UserControl, INotifyPropertyChanged {
        public static readonly DependencyProperty SelectedViaProperty =
            DependencyProperty.Register(
                nameof(SelectedVia),
                typeof(Models.Map.Via),
                typeof(ViaSelector),
                new PropertyMetadata(null, OnSelectedViaChanged));

        public Models.Map.Via? SelectedVia {
            get => (Models.Map.Via)GetValue(SelectedViaProperty);
            set => SetValue(SelectedViaProperty, value);
        }

        public string SelectedViaText =>
            SelectedVia == null
                ? "Ninguna vía seleccionada"
                : SelectedVia.PrettyName;

        public string ButtonText =>
            SelectedVia == null
                ? "Seleccionar"
                : "Cambiar";

        public ViaSelector() {
            InitializeComponent();
            // Eliminamos "this.DataContext = this;"
        }

        private static void OnSelectedViaChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {
            var control = (ViaSelector)d;

            // Notificamos el cambio a la vista
            control.PropertyChanged?.Invoke(control, new PropertyChangedEventArgs(nameof(SelectedViaText)));
            control.PropertyChanged?.Invoke(control, new PropertyChangedEventArgs(nameof(ButtonText)));
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e) {
            var window = new ViaSelectorWindow(SelectedVia) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            window.OnViaSelected += (s, via) => {
                SelectedVia = via;
            };

            if (window.ShowDialog() == true) {
                SelectedVia = window.SelectedVia;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}