using Aconcagua.Services.Classic;
using Aconcagua.ViewModels.Routes;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RouteCreationWindow.xaml
    /// </summary>
    public partial class RouteCreationWindow : Window {


        public Models.Classic.Route? Created { get; set; } = null;
        public RouteCreationViewModel ViewModel { get; set; }

        public RouteCreationWindow() {
            InitializeComponent();
            var ilr = Aconcagua.App.ServiceProvider.GetService<ItineraryLocalRepository>()!;
            if (ilr.current != null) {
                var routeService = Aconcagua.App.ServiceProvider.GetService<RouteService>()!;
                ViewModel = new RouteCreationViewModel(ilr.current, routeService);
                ViewModel.OnSuccess += (s, e) => {
                    this.Created = e;
                    MessageBox.Show($"Se creó la ruta #{e.Id} con sus horarios. ", $"Éxito");
                    DialogResult = true;
                    this.Close();
                };
                DataContext = ViewModel;
            }
        }


        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
            return;
        }
    }
}
