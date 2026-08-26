using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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
    public partial class DockScheduleManager : UserControl, INotifyPropertyChanged, LoggableWindow {
        private readonly Models.Classic.Dock _targetDock;
        private readonly Models.Classic.Route _currentRoute;
        private readonly RouteService _routeService;
        private readonly MarkerDesignRepository _markerDesignRepository;

        // private List<ScheduleDto> _schedules = new();
        private ObservableCollection<Schedule> _schedules = new();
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

        public DockScheduleManager(Models.Classic.Dock dock, Models.Classic.Route currentRoute, RouteService routeService, MarkerDesignRepository markerDesignRepository) {
            InitializeComponent();
            _targetDock = dock;
            _currentRoute = currentRoute;
            _routeService = routeService;
            _markerDesignRepository = markerDesignRepository;
            DataContext = this;
            logger = new StatusLogger(this);
            this.panelHeader.Title = $"Horarios para: {dock.Name}";
            TxtTimeInput.Value = DateTime.Now;
            LoadDataAsync();
        }

        private async void LoadDataAsync() {
            IsBusy = true;

            await _routeService
                .SpringGetSchedules(_currentRoute.Id)
                .Ok(x => {
                    var allSchedules = x.Content;
                    _schedules = new ObservableCollection<Schedule>(allSchedules.Where<Schedule>(s => s.Dock.Id == _targetDock.Id).OrderBy(s => s.Time));
                    _markerDesignRepository.Find(_targetDock.Id, marker => {
                        marker.ClearSchedules(); 
                        foreach (var schedule in _schedules) {
                            marker.AddOrUpdateSchedule(schedule); 
                        }
                        LstSchedules.ItemsSource = _schedules;
                        logger.Log($"Se actualizaron los horarios de la ruta #{_currentRoute.Id}.");
                    });
                })
                .RunAsync();
            IsBusy = false;
        }

        private async void BtnAddSchedule_Click(object sender, RoutedEventArgs e) {
            IsBusy = true;
            logger.Log("Añadiendo horario...");
            DateTime? val = TxtTimeInput.Value;
            if (val == null) {
                IsBusy = false;
                return;
            }
            TimeOnly timeOnly = TimeOnly.FromDateTime(val.Value);
            await _routeService
                .SpringCreateSchedule(_currentRoute.Id, _targetDock.Id, timeOnly)
                .Ok(createdSchedule => {
                    logger.Log("Horario registrado con éxito!"); 
                    TxtTimeInput.Text = "00:00:00";
                    _schedules.Add(createdSchedule);
                    IsBusy = false;
                    _markerDesignRepository.Find(_targetDock.Id, marker => {
                        marker.ClearStopovers();
                        foreach (var schedule in _schedules) {
                            marker.AddOrUpdateSchedule(schedule);
                        }
                    });
                })
                .RunAsync();
            IsBusy = false;
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Schedule selected) {
                IsBusy = true;
                logger.Log("Eliminando horario...");

                await _routeService
                    .SpringDeleteSchedule(selected.Id)
                    .Ok(s => {
                        logger.Log("Horario eliminado con éxito!");
                        IsBusy = false;
                        _schedules.Remove(selected);
                        _markerDesignRepository.Find(_targetDock.Id, marker => {
                            marker.ClearSchedules();
                            foreach (var schedule in _schedules) {
                                marker.AddOrUpdateSchedule(schedule);
                            }
                        });
                    })
                    .RunAsync();
                IsBusy = false;
            } else {
                logger.QuickLog("Elija un horario primero.");
            }
        }

        private void LstSchedules_SelectionChanged(object sender, SelectionChangedEventArgs e) { }
    }
}
