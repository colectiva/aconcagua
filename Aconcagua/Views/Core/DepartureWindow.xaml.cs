using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.ViewModels.Departures;
using Aconcagua.Views.Branch.Controls;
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

namespace Aconcagua.Views.Core {
    /// <summary>
    /// Interaction logic for DepartureWindow.xaml
    /// </summary>
    public partial class DepartureWindow : UserControl {
        private readonly BranchService _branchService = Aconcagua.App.ServiceProvider.GetRequiredService<BranchService>()!;
        private readonly DeparturesViewModel _viewModel = Aconcagua.App.ServiceProvider.GetRequiredService<DeparturesViewModel>()!;


        public DepartureWindow() {
            InitializeComponent();
            DataContext = _viewModel;
            LstDepartures.SelectionChanged += LstDepartures_SelectionChanged;

        }

        private void LstDepartures_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstDepartures.SelectedItem is not Departure departure) {
                if (Window.GetWindow(this) is MainWindow mainWindow)
                    mainWindow.CloseSidePanel("R0");
                return;
            }

            _viewModel.SelectedDeparture = departure;

            if(Window.GetWindow(this) is MainWindow window) {
                var r = new BranchOperationEditor();
                
                window.ShowPanelR0(r);
            }

        }

        private void Window_Loaded(object sender, RoutedEventArgs e) {
            _viewModel.LoadDeparturesCommand.Execute(null);
        }
    }
}
