using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for DockStopoverManager.xaml
    /// </summary>
    public partial class DockStopoverManager : UserControl, INotifyPropertyChanged, LoggableWindow {
        private readonly Models.Classic.Dock _targetDock;
        private readonly ItineraryService _itineraryService;
        private readonly ItineraryLocalRepository _itineraryLocalRepository;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        // private List<Stopover> _stopovers = new(); 
        private ObservableCollection<Stopover> _stopovers = new();
        TextBlock LoggableWindow.LogText => this.LogText;
        private readonly StatusLogger logger;

        public event PropertyChangedEventHandler PropertyChanged;

        private bool _isBusy;
        public bool IsBusy {
            get => _isBusy;
            set {
                _isBusy = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotBusy)));
            }
        }

        public bool IsNotBusy => !IsBusy;

        public DockStopoverManager(Models.Classic.Dock dock) {
            InitializeComponent();
            _targetDock = dock;
            _itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;
            _itineraryLocalRepository = Aconcagua.App.ServiceProvider.GetService<ItineraryLocalRepository>()!;
            _markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
            DataContext = this;
            logger = new StatusLogger(this);
            TxtDistanceInput.Text = "00:00:00";
            this.panelHeader.Title = $"Paradas para: {dock.Name}";
            LoadDataAsync();
        }

        private async void LoadDataAsync() {
            if (_itineraryLocalRepository.current == null) return;
            IsBusy = true;

            await tq.RunTaskAsync("Descargando información de paradas", async (p, t) => {
                await _itineraryService
                .SpringGetStopovers(_itineraryLocalRepository.current.Id)
                .WithCancellation(t)
                .ReportProgress(p)
                .Ok(async (allStopovers) => {
                    // _stopovers = allStopovers.Where(s => s.DockId == _targetDock.Id).ToList();
                    await tq.RunTaskAsync("Renderizando paradas", async (p1, t1) => {
                        _stopovers = new ObservableCollection<Stopover>(allStopovers.Where(s => s.Dock.Id == _targetDock.Id));
                        double to = _stopovers.Count;
                        double c = 0;
                        _markerDesignRepository.Find(_targetDock.Id, async (marker) => {
                            marker.ClearStopovers();
                            foreach (var stopover in _stopovers) {
                                marker.AddOrUpdateStopover(stopover);
                                c++;
                                p1.Report((int)Math.Round((c / to) * 100));
                                await Task.Delay(1);
                            }
                        });
                    });
                    LstStopovers.ItemsSource = _stopovers;
                    logger.Log($"Se actualizaron las paradas del itinerario #{_itineraryLocalRepository.current.Id}.");
                })
                .RunAsync();
            });
            IsBusy = false;
        }

        private async void BtnAddStopover_Click(object sender, RoutedEventArgs e) {
            if (_itineraryLocalRepository.current == null) return;
            IsBusy = true;
            logger.Log("Añadiendo parada...");
            TimeSpan? val = TxtDistanceInput.Value;
            if (val == null) return;
            await tq.RunTaskAsync("Registrando parada", async (p1, t1) => {
                await _itineraryService
                    .SpringAddStopover(_itineraryLocalRepository.current.Id, _targetDock.Id, ((int)val.Value.TotalSeconds))
                    .Debug().WithCancellation(t1).ReportProgress(p1)
                    .Ok(stopover => {
                        logger.Log("Parada registrada con éxito!");
                        _stopovers.Add(stopover);
                        TxtDistanceInput.Text = "00:00:00";
                        IsBusy = false;
                        _markerDesignRepository.Find(_targetDock.Id, marker => {
                            marker.ClearStopovers();
                            foreach (var stopover in _stopovers) {
                                marker.AddOrUpdateStopover(stopover);
                            }
                        });
                    })
                    .FatalError(err => {
                        MessageBox.Show($"Error: {err.Message}", "Error");
                        logger.Log("Hubo un error al intentar guardar la parada. ");
                    })
                    .RunAsync();
            });
            IsBusy = false;
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (LstStopovers.SelectedItem is Stopover selected) {
                Debug.WriteLine($"Stopover selected to remove: #{selected.Id}");

                await tq.RunTaskAsync("Eliminando parada", async (p, t) => {
                    await _itineraryService
                    .SpringDeleteStopover(selected.Id)
                    .WithCancellation(t).ReportProgress(p)
                    .NoContent(status => {
                        int ppl = ((int)status);
                        if (ppl >= 200 && ppl < 300) {
                            _stopovers.Remove(selected);
                            logger.Log("Parada eliminada. ");
                            IsBusy = false;
                            _markerDesignRepository.Find(_targetDock.Id, marker => {
                                marker.ClearStopovers();
                                foreach (var stopover in _stopovers) {
                                    marker.AddOrUpdateStopover(stopover);
                                }
                            });
                        }
                    })
                    .RunAsync();
                }); IsBusy = false;
            }
        }

        private void LstStopovers_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            // BtnDeleteStopover.IsEnabled = LstStopovers.SelectedItem != null;
        }
    }
}
