using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.ViewModels.Branches;
using Aconcagua.ViewModels.Routes;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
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

namespace Aconcagua.Views.Branch.Windows {
    /// <summary>
    /// Interaction logic for BranchCreationWindow.xaml
    /// </summary>
    public partial class BranchCreationWindow : Window {
        public Models.Classic.Branch? Created { get; set; } = null;
        public BranchCreationViewModel ViewModel { get; set; }

        public BranchCreationWindow(Models.Classic.Dock dock) {
            InitializeComponent();
            var b = Aconcagua.App.ServiceProvider.GetService<BranchService>()!;
            if (dock != null) {
                ViewModel = new BranchCreationViewModel(dock, b);
                ViewModel.OnSuccess += (s, e) => {
                    this.Created = e;
                    MessageBox.Show($"Se creó el ramal #{e.Id}. ", $"Éxito");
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
