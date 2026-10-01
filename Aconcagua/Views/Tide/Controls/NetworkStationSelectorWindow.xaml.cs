using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Classic.Hydrology;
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

namespace Aconcagua.Views.Tide.Controls {
    /// <summary>
    /// Interaction logic for NetworkStationSelectorWindow.xaml
    /// </summary>
    public partial class NetworkStationSelectorWindow : Window {
        private readonly NetworkStationService networkStationService =
           Aconcagua.App.ServiceProvider
               .GetService<NetworkStationService>()!;

        private readonly TaskQueueService _tqs =
            Aconcagua.App.ServiceProvider
                .GetService<TaskQueueService>()!;

        private readonly Paginator<NetworkStation> paginator;

        private bool _initializingSelection;

        public NetworkStation? SelectedStation { get; private set; }

        public NetworkStationSelectorWindow(NetworkStation? initialStation = null) {
            InitializeComponent();

            SelectedStation = initialStation;

            networkStationService =
                Aconcagua.App.ServiceProvider
                    .GetService<NetworkStationService>()!;

            paginator = new Paginator<NetworkStation>()
                .Loader(async (page, size) => {
                    var result = new Page<NetworkStation>();

                    await _tqs.RunTaskAsync(
                        $"Cargando estaciones hidrográficas (Página {page})",
                        async (progress, token) => {
                            await networkStationService
                                .SearchSync(page, size)
                                .Debug()
                                .WithCancellation(token)
                                .ReportProgress(progress)
                                .Ok(p => {
                                    result = p;
                                })
                                .RunAsync();
                        });

                    return result;
                });

            MainPaginatorControl.Paginator = paginator;
            LstBranches.ItemsSource = paginator.Items;

            Loaded += BranchSelectorWindow_Loaded;
        }

        private async void BranchSelectorWindow_Loaded(
            object sender,
            RoutedEventArgs e) {
            await paginator.Load();

            if (SelectedStation != null) {
                _initializingSelection = true;

                LstBranches.SelectedItem =
                    paginator.Items.FirstOrDefault(
                        x => x.Id == SelectedStation.Id);

                _initializingSelection = false;
            }
        }

        private void LstBranches_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            if (_initializingSelection)
                return;
            if (LstBranches.SelectedItem is NetworkStation selected) {
                SelectedStation = selected;

                DialogResult = true;
            }
        }
    }
}
