using Aconcagua.Models.Classic;
using Aconcagua.ViewModels.Departures;
using Aconcagua.Views.Route.Controls;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Branch.Controls {
    /// <summary>
    /// Interaction logic for BranchOperationEditor.xaml
    /// </summary>
    public partial class BranchOperationEditor : UserControl {
        private DeparturesViewModel viewModel = Aconcagua.App.ServiceProvider.GetRequiredService<DeparturesViewModel>()!;

        public event EventHandler? OperationChanged;

        public BranchOperationEditor() {
            InitializeComponent();

            DataContext = viewModel;

        }


       

        public class StatusOption {
            public string Text { get; set; } = "";
            public OperationStatus? Value { get; set; }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e) {
            await viewModel.EmitOperationAsync();
        }

        private async void BtnDelete_Click(object sender, RoutedEventArgs e) {
            await viewModel.DeleteOperationAsync();
        }
    }
}
