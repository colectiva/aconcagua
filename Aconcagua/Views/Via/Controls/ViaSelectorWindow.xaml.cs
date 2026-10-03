using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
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

namespace Aconcagua.Views.Via.Controls {
    /// <summary>
    /// Interaction logic for ViaSelectorWindow.xaml
    /// </summary>
    public partial class ViaSelectorWindow : Window {
        private readonly ViaService _viaService =
            Aconcagua.App.ServiceProvider
                .GetService<ViaService>()!;

        private readonly TaskQueueService _tqs =
            Aconcagua.App.ServiceProvider
                .GetService<TaskQueueService>()!;

        private readonly Paginator<Models.Map.Via> paginator;

        private bool _initializingSelection;

        public Models.Map.Via? SelectedVia { get; private set; }

        public event EventHandler<Models.Map.Via?> OnViaSelected;

        public ViaSelectorWindow(Models.Map.Via? initialVia = null) {
            InitializeComponent();

            SelectedVia = initialVia;

            _viaService =
                Aconcagua.App.ServiceProvider
                    .GetService<ViaService>()!;

            paginator = new Paginator<Models.Map.Via>()
                .Loader(async (page, size) => {
                    var result = new Page<Models.Map.Via>();

                    await _tqs.RunTaskAsync(
                        $"Cargando ramales (Página {page})",
                        async (progress, token) => {
                            await _viaService
                                .Page(page, size)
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

            Loaded += ViaSelectorWindow_Loaded;
        }

        private async void ViaSelectorWindow_Loaded(
            object sender,
            RoutedEventArgs e) {
            await paginator.Load();

            if (SelectedVia != null) {
                _initializingSelection = true;

                LstBranches.SelectedItem =
                    paginator.Items.FirstOrDefault(
                        x => x.Id == SelectedVia.Id);

                _initializingSelection = false;
            }
        }

        private void LstBranches_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            if (_initializingSelection)
                return;
            if (LstBranches.SelectedItem is Models.Map.Via branch) {
                SelectedVia = branch;
                
                OnViaSelected?.Invoke(this, SelectedVia);

                DialogResult = true;
            }
        }
    }
}

