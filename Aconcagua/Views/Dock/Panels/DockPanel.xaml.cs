using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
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

namespace Aconcagua.Views.Dock.Panels {
    /// <summary>
    /// Interaction logic for DockPanel.xaml
    /// </summary>
    public partial class DockPanel : UserControl {

        private readonly DockService _dockService;
        private readonly MapService _mapService;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly Paginator<Models.Classic.Dock> _paginator;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public bool NeedsRestart { get; set; } = true;

        public DockPanel() {
            InitializeComponent();
            this._dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            this._mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            this._markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
            this._paginator = new Paginator<Models.Classic.Dock>()
                .PageSize(8)
                .Loader(async (p, s) => {

                    var page = new Page<Models.Classic.Dock>();

                    await tq.RunTaskAsync("Descargando información de muelles", async (pr, tk) => {
                        var position = _mapService.Map.Position;
                        var finalPage = NeedsRestart ? 0 : p;
                        this.NeedsRestart = false;
                        await _dockService
                            .Search(this.qTxt.Text, position, p, s)
                            .WithCancellation(tk)
                            .ReportProgress(pr)
                            .Ok(res => {
                                page = res;
                            })
                            .RunAsync();
                    });

                    await tq.RunTaskAsync("Renderizando muelles", async (p, t) => {
                        double total = page.Content.Count;
                        double c = 0;
                        foreach (var dock in page.Content) {
                            this._markerDesignRepository.AddOrUpdate(dock);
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

        private void Map_OnPositionChanged(GMap.NET.PointLatLng _point) {
            this.NeedsRestart = true;
        }

        private async void SearchButton_Click(object sender, RoutedEventArgs e) {
            await this._paginator.First();
        }
    }
}
