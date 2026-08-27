using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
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
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly Paginator<Models.Classic.Dock> _paginator;

        public DockPanel() {
            InitializeComponent();
            this._dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            this._markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
            this._paginator = new Paginator<Models.Classic.Dock>()
                .PageSize(8)
                .Loader(async (p, s) => {
                    var page = new Page<Models.Classic.Dock>();
                    await _dockService
                        .SpringPage(p, s)
                        .Ok(res => {
                            page = res;
                        })
                        .RunAsync();
                    foreach(var dock in page.Content) {
                        this._markerDesignRepository.AddOrUpdate(dock);
                    }
                    return page;
                });
            this.MainPaginatorControl.Paginator = this._paginator;
            this.DockList.ItemsSource = this._paginator.Items;
            this._paginator.Load();
        }
    }
}
