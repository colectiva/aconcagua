using Aconcagua.ViewModels.Routes;
using System.Windows;

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RouteEditWindow.xaml
    /// </summary>
    public partial class RouteEditWindow : Window {

        public Models.Classic.Route File;

        public RouteEditionViewModel ViewModel { get; set; }
        public RouteEditWindow() {
            InitializeComponent();
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
            return;
        }

        public RouteEditWindow(int id): this() {
            ViewModel = new RouteEditionViewModel(id);
            ViewModel.OnSuccess += (s, e) => {
                MessageBox.Show($"Se modificó la ruta #{e.Id}. ", $"Éxito");
                DialogResult = true;
                File = e;
                this.Close();
            };
            DataContext = ViewModel;

        }

        public RouteEditWindow(Models.Classic.Route data) : this() {
            ViewModel = new RouteEditionViewModel(data);
            ViewModel.OnSuccess += (s, e) => {
                MessageBox.Show($"Se modificó la ruta #{e.Id}. ", $"Éxito");
                DialogResult = true;
                File = e;
                this.Close();
            };
            DataContext = ViewModel;

        }

    }
}
