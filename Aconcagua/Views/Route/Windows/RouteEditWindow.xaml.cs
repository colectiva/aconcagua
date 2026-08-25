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
    /// Interaction logic for RouteEditWindow.xaml
    /// </summary>
    public partial class RouteEditWindow : Window {

        private readonly CompanyService companyService;
        public Models.Classic.Route File;

        public RouteEditionViewModel ViewModel { get; set; }
        public RouteEditWindow(CompanyService companyService) {
            InitializeComponent();
            this.companyService = companyService;
            this.CmbCompanies.LoadDataAsync(companyService);
        }

        private void CompanySelector_OnCompanySelected(object sender, Models.Classic.Company e) {
            ViewModel.SelectedCompany = e;
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
            return;
        }

        public RouteEditWindow(int id, RouteService rs, CompanyService cs): this(cs) {
            ViewModel = new RouteEditionViewModel(id, rs);
            ViewModel.OnSuccess += (s, e) => {
                MessageBox.Show($"Se modificó la ruta #{e.Id}. ", $"Éxito");
                DialogResult = true;
                File = e;
                this.Close();
            };
            DataContext = ViewModel;

        }

        public RouteEditWindow(Models.Classic.Route data, RouteService rs, CompanyService cs) : this(cs) {
            ViewModel = new RouteEditionViewModel(data, rs);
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
