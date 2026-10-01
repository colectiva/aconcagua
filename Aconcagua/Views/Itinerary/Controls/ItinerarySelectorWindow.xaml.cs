using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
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

namespace Aconcagua.Views.Itinerary.Controls {
    /// <summary>
    /// Interaction logic for ItinerarySelectorWindow.xaml
    /// </summary>
    public partial class ItinerarySelectorWindow : Window {
        private readonly ItineraryService _itineraryService =
            Aconcagua.App.ServiceProvider
                .GetService<ItineraryService>()!;

        private readonly TaskQueueService _tqs =
            Aconcagua.App.ServiceProvider
                .GetService<TaskQueueService>()!;

        private readonly Paginator<Models.Classic.Itinerary> paginator;

        private bool _initializingSelection;

        public Models.Classic.Itinerary? SelectedItinerary { get; private set; }

        public ItinerarySelectorWindow(Models.Classic.Itinerary? initialBranch = null) {
            InitializeComponent();

            SelectedItinerary = initialBranch;

            _itineraryService =
                Aconcagua.App.ServiceProvider
                    .GetService<ItineraryService>()!;

            paginator = new Paginator<Models.Classic.Itinerary>()
                .Loader(async (page, size) => {
                    var result = new Page<Models.Classic.Itinerary>();

                    await _tqs.RunTaskAsync(
                        $"Cargando ramales (Página {page})",
                        async (progress, token) => {
                            await _itineraryService
                                .SpringPage(page, size)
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

            if (SelectedItinerary != null) {
                _initializingSelection = true;

                LstBranches.SelectedItem =
                    paginator.Items.FirstOrDefault(
                        x => x.Id == SelectedItinerary.Id);

                _initializingSelection = false;
            }
        }

        private void LstBranches_SelectionChanged(
            object sender,
            SelectionChangedEventArgs e) {
            if (_initializingSelection)
                return;
            if (LstBranches.SelectedItem is Models.Classic.Itinerary branch) {
                SelectedItinerary = branch;

                DialogResult = true;
            }
        }
    }
}
