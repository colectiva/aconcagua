using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for DockScheduleManager.xaml
    /// </summary>
    public partial class DockScheduleManager : Window, INotifyPropertyChanged, LoggableWindow {
        private readonly Models.Dock _targetDock;
        private readonly Models.Route _currentRoute;
        private readonly RouteService _routeService;
        private readonly MarkerDesignRepository _markerDesignRepository;

        private List<ScheduleDto> _schedules = new();
        TextBlock LoggableWindow.LogText => this.LogText;
        private readonly StatusLogger logger;

        public event PropertyChangedEventHandler? PropertyChanged;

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

        public DockScheduleManager(Models.Dock dock, Models.Route currentRoute, RouteService routeService, MarkerDesignRepository markerDesignRepository) {
            InitializeComponent();
            _targetDock = dock;
            _currentRoute = currentRoute;
            _routeService = routeService;
            _markerDesignRepository = markerDesignRepository;
            DataContext = this;
            logger = new StatusLogger(this);
            Title = $"Horarios para: {dock.Name}";

            // Inicializar el TimePicker con la hora actual redondeda
            TxtTimeInput.Value = DateTime.Now;

            LoadDataAsync();
        }

        private async void LoadDataAsync() {
            IsBusy = true;

            // Obtener todos los horarios de la ruta actual y filtrar las de este muelle
            var allSchedules = await _routeService.GetSchedulesFrom(_currentRoute.Id);
            _schedules = allSchedules.Where(s => s.DockId == _targetDock.Id).OrderBy(s => s.Time).ToList();

            _markerDesignRepository.Find(_targetDock.Id, marker => {
                marker.ClearSchedules(); // Asumiendo que agregaste este método a tu DockMarker
                foreach (var schedule in _schedules) {
                    marker.AddOrUpdateSchedule(schedule); // Asumiendo que agregaste este método
                }
            });

            LstSchedules.ItemsSource = _schedules;
            IsBusy = false;
            logger.Log($"Se actualizaron los horarios de la ruta #{_currentRoute.Id}.");
        }

        private async void BtnAddSchedule_Click(object sender, RoutedEventArgs e) {
            IsBusy = true;
            logger.Log("Añadiendo horario...");

            DateTime? val = TxtTimeInput.Value;
            if (val == null) {
                IsBusy = false;
                return;
            }

            // Convertimos el DateTime del TimePicker a TimeOnly para el servicio
            TimeOnly timeOnly = TimeOnly.FromDateTime(val.Value);

            // Llamada al servicio
            var createdSchedule = await _routeService.createSchedule(_currentRoute.Id, _targetDock.Id, timeOnly);

            if (createdSchedule != null) {
                logger.Log("Horario registrado con éxito!");
                LoadDataAsync(); // Recargar lista
            } else {
                logger.Log("Hubo un error al intentar guardar el horario.");
                MessageBox.Show("Error al guardar el horario.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
            }
            IsBusy = false;
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is ScheduleDto selected) {
                IsBusy = true;
                logger.Log("Eliminando horario...");

                bool success = await _routeService.deleteSchedule(selected.Id);

                if (success) {
                    logger.Log("Horario eliminado con éxito!");
                    LoadDataAsync();
                } else {
                    MessageBox.Show("Error al eliminar el horario.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                }
                IsBusy = false;
            } else {
                logger.QuickLog("Elija un horario primero.");
            }
        }

        private void LstSchedules_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            // Lógica adicional de selección si es necesaria
        }
    }
}
