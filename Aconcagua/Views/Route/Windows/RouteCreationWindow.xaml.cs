using Aconcagua.Services.Classic;
using Aconcagua.ViewModels.Routes;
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

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RouteCreationWindow.xaml
    /// </summary>
    public partial class RouteCreationWindow : Window {

        private readonly CompanyService companyService;

        public Models.Classic.Route? Created { get; set; } = null;
        public RouteCreationViewModel ViewModel { get; set; }

        public RouteCreationWindow(Models.Classic.Itinerary itinerary, CompanyService companyService, RouteService routeService) {
            InitializeComponent();
            this.companyService = companyService;
            ViewModel = new RouteCreationViewModel(itinerary, routeService);
            ViewModel.OnSuccess += (s, e) => {
                this.Created = e;
                MessageBox.Show($"Se creó la ruta #{e.Id} con sus horarios. ", $"Éxito");
                DialogResult = true;
                this.Close();
            };
            this.CmbCompanies.LoadDataAsync(companyService);
            DataContext = ViewModel;
        }

        private void CompanySelector_OnCompanySelected(object sender, Models.Classic.Company e) {
            ViewModel.SelectedCompany = e;
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
            return;
        }
    }
}
