using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Classic.Hydrology;
using Aconcagua.Services.Map;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Tide.Panels {
    /// <summary>
    /// Interaction logic for NetworkStationsPanel.xaml
    /// </summary>
    public partial class NetworkStationsPanel : UserControl {
        public NetworkStationsPanel() {
            InitializeComponent();
            this._nsService = Aconcagua.App.ServiceProvider.GetService<NetworkStationService>()!;
            this._mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            this._nsLocalManager = Aconcagua.App.ServiceProvider.GetService<NetworkStationLocalManager>()!;
            this._paginator = new Paginator<NetworkStation>()
                .PageSize(8)
                .Loader(async (p, s) => {

                    var page = new Page<NetworkStation>();

                    await tq.RunTaskAsync("Descargando información de estaciones hidrológicas", async (pr, tk) => {
                        var position = _mapService.Map.Position;
                        var finalPage = NeedsRestart ? 0 : p;
                        this.NeedsRestart = false;
                        await _nsService
                            .SearchSync(p, s)
                            .WithCancellation(tk)
                            .ReportProgress(pr)
                            .Ok(res => {
                                page = res;
                            })
                            .RunAsync();
                    });

                    await tq.RunTaskAsync("Renderizando estaciones hidrológicas", async (p, t) => {
                        double total = page.Content.Count;
                        double c = 0;
                        foreach (var dock in page.Content) {
                            this._nsLocalManager.AddOrUpdate(dock);
                            c++;
                            p.Report((int)Math.Round((c / total) * 100));
                            Task.Delay(1);
                        }
                        p.Report(100);
                    });
                    return page;
                });
            this.MainPaginatorControl.Paginator = this._paginator;
            this.DockList.ItemsSource = this._paginator.Items;
            this._mapService.Map.OnPositionChanged += Map_OnPositionChanged;
            this._paginator.Load();
        }

        private readonly NetworkStationService _nsService;
        private readonly MapService _mapService;
        private readonly NetworkStationLocalManager _nsLocalManager;
        private readonly Paginator<NetworkStation> _paginator;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public bool NeedsRestart { get; set; } = true;


        private void Map_OnPositionChanged(GMap.NET.PointLatLng _point) {
            this.NeedsRestart = true;
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e) {
            await this._paginator.First();
        }


        private void DockList_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (this.DockList.SelectedItem is NetworkStation station && Window.GetWindow(this) is MainWindow window) {
                var panel = new TideChartPanel(station);
                window.ShowPanelR1(panel);
            }
        }
    }
}
