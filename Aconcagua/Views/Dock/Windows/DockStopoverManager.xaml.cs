using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for DockStopoverManager.xaml
    /// </summary>
    public partial class DockStopoverManager : UserControl, INotifyPropertyChanged, LoggableWindow {
        private readonly Models.Classic.Dock _targetDock;
        private readonly Models.Classic.Itinerary _currentItinerary;
        private readonly ItineraryService _itineraryService;
        private readonly MarkerDesignRepository _markerDesignRepository;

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
                // Avisamos a la UI que actualizaron estas variables
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotBusy)));
            }
        }

        // Propiedad invertida para enlazar fácil al IsEnabled
        public bool IsNotBusy => !IsBusy;

        public DockStopoverManager(Models.Classic.Dock dock, Models.Classic.Itinerary currentItinerary, ItineraryService itineraryService, MarkerDesignRepository markerDesignRepository) {
            InitializeComponent();
            _targetDock = dock;
            _currentItinerary = currentItinerary;
            _itineraryService = itineraryService;
            _markerDesignRepository = markerDesignRepository; 
            DataContext = this;
            logger = new StatusLogger(this);
            TxtDistanceInput.Text = "00:00:00";
            this.panelHeader.Title = $"Paradas para: {dock.Name}";
            LoadDataAsync();
        }

        private async void LoadDataAsync() {
            IsBusy = true;
            await _itineraryService
                .SpringGetStopovers(_currentItinerary.Id)
                .Ok(allStopovers => {
                    // _stopovers = allStopovers.Where(s => s.DockId == _targetDock.Id).ToList();
                    _stopovers = new ObservableCollection<Stopover>(allStopovers.Where(s => s.Dock.Id == _targetDock.Id));
                    _markerDesignRepository.Find(_targetDock.Id, marker => {
                        marker.ClearStopovers();
                        foreach (var stopover in _stopovers) {
                            marker.AddOrUpdateStopover(stopover);
                        }
                    });
                    LstStopovers.ItemsSource = _stopovers;
                    logger.Log($"Se actualizaron las paradas del itinerario #{_currentItinerary.Id}.");
                })
                .RunAsync();
            IsBusy = false;
        }

        private async void BtnAddStopover_Click(object sender, RoutedEventArgs e) {
            IsBusy = true;
            logger.Log("Añadiendo parada...");
            TimeSpan? val = TxtDistanceInput.Value;
            if (val == null) return;
            await _itineraryService
                .SpringAddStopover(_currentItinerary.Id, _targetDock.Id, ((int)val.Value.TotalSeconds))
                .Debug()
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
            IsBusy = false;
        }

        [Obsolete]
        private async void BtnDeleteStopover_Click(object sender, RoutedEventArgs e) {
            if (LstStopovers.SelectedItem is Stopover selected) {
                Debug.WriteLine($"Stopover selected to remove: #{selected.Id}");
                await _itineraryService
                    .DeleteStopover(selected.Id)
                    .NoContent(status => {
                        int ops = ((int)status);
                        if(ops >= 200 && ops < 300) {
                            _stopovers.Remove(selected);
                            LstStopovers.ItemsSource = new List<Stopover>();
                            logger.Log("Parada eliminada. ");
                        }
                    })
                    .RunAsync();
            }
        }
        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (LstStopovers.SelectedItem is Stopover selected) {
                Debug.WriteLine($"Stopover selected to remove: #{selected.Id}");
                await _itineraryService
                    .SpringDeleteStopover(selected.Id)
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
            }
        }

        private void LstStopovers_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            // BtnDeleteStopover.IsEnabled = LstStopovers.SelectedItem != null;
        }
    }
}
