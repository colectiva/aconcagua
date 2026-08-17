using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using System;
using System.Collections.Generic;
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
    public partial class DockStopoverManager : Window, INotifyPropertyChanged, LoggableWindow {
        private readonly Models.Dock _targetDock;
        private readonly ItineraryDto _currentItinerary;
        private readonly ItineraryService _itineraryService;
        private readonly MarkerDesignRepository _markerDesignRepository;

        private List<Stopover> _stopovers = new();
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

        public DockStopoverManager(Models.Dock dock, ItineraryDto currentItinerary, ItineraryService itineraryService, MarkerDesignRepository markerDesignRepository) {
            InitializeComponent();
            _targetDock = dock;
            _currentItinerary = currentItinerary;
            _itineraryService = itineraryService;
            _markerDesignRepository = markerDesignRepository; 
            DataContext = this;
            logger = new StatusLogger(this);
            Title = $"Paradas para: {dock.Name}";
            LoadDataAsync();
        }

        private async void LoadDataAsync() {
            // Obtener todas las paradas del itinerario actual y filtrar las de este muelle
            IsBusy = true;
            var allStopovers = await _itineraryService.list(_currentItinerary.Id);
            _stopovers = allStopovers.Where(s => s.DockId == _targetDock.Id).ToList();
            _markerDesignRepository.Find(_targetDock.Id, marker => {
                marker.ClearStopovers();
                foreach(var stopover in _stopovers) {
                    marker.AddOrUpdateStopover(stopover);
                }
            });
            LstStopovers.ItemsSource = _stopovers;
            IsBusy = false;
            logger.Log($"Se actualizaron las paradas del itinerario #{_currentItinerary.Id}.");
        }

        private async void BtnAddStopover_Click(object sender, RoutedEventArgs e) {
            IsBusy = true;
            logger.Log("Añadiendo parada...");
            TimeSpan? val = TxtDistanceInput.Value;
            if (val == null || val.Value == null) return;

            // Llamada al servicio para crear la parada en el backend
            bool success = await _itineraryService.createStopover(_currentItinerary.Id, _targetDock.Id, ((int)val.Value.TotalSeconds));

            if (success) {
                logger.Log("Parada registrada con éxito!");
                LoadDataAsync(); // Recargar lista
                TxtDistanceInput.Text = "00:00:00";
            } else {
                logger.Log("Hubo un error al intentar guardar la parada. ");
                MessageBox.Show("Error al guardar la parada.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsBusy = false;
        }

        private async void BtnDeleteStopover_Click(object sender, RoutedEventArgs e) {
            if (LstStopovers.SelectedItem is Stopover selected) {
                Debug.WriteLine($"Stopover selected to remove: #{selected.Id}");
                bool success = await _itineraryService.deleteStopover(selected.Id);
                if (success) {
                    LoadDataAsync();
                } else {
                    MessageBox.Show("Error al eliminar la parada.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
            }
        }
        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Stopover selected) {
                IsBusy = true;
                logger.Log("Eliminando parada...");

                bool success = await _itineraryService.deleteStopover(selected.Id);

                if (success) {
                    logger.Log("Parada eliminada con éxito! ");
                    LoadDataAsync();
                } else {
                    MessageBox.Show("Error al eliminar la parada.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                IsBusy = false;
            } else {
                logger.QuickLog("Elija una parada primero. ");
            }
        }

        private void LstStopovers_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            // BtnDeleteStopover.IsEnabled = LstStopovers.SelectedItem != null;
        }
    }
}
