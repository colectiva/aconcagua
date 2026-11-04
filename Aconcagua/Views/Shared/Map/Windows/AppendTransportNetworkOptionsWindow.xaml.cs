using System.Windows;

namespace Aconcagua.Views.Shared.Map.Windows {
    public partial class AppendTransportNetworkOptionsWindow : Window {
        public bool InvertSequences => InvertedRadioButton.IsChecked == true;

        public AppendTransportNetworkOptionsWindow() {
            InitializeComponent();
        }

        private void Accept_Click(object sender, RoutedEventArgs e) {
            DialogResult = true;
        }

        private void Cancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }
    }
}
