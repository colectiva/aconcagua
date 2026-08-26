using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map.Impl;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Route;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;

namespace Aconcagua.Views.Shared.Map {
    public class RouteLocalRepository {

        private readonly MapOverlayServiceImpl mos;
        private readonly GMapControl mapControl;
        private readonly RouteService routeService;
        private readonly MarkerDesignRepository markerDesignRepository;

        public Models.Classic.Route? current { get; set; }
        private readonly Dictionary<int, Schedule> _repository = new();

        public event EventHandler<Models.Classic.Route?>? OnRouteStateChanged;

        public RouteLocalRepository(MapOverlayServiceImpl mos, GMapControl mapControl, RouteService routeService, MarkerDesignRepository markerDesignRepository) {
            this.mos = mos;
            this.mapControl = mapControl;
            this.routeService = routeService;
            this.markerDesignRepository = markerDesignRepository;
        }

        public void ClearCurrentRoute() {
            markerDesignRepository.ToggleRouteMode(false); // Asumiendo que crearás este método similar a ToggleItineraryMode

            foreach (var schedule in _repository.Values) {
                var dockMarker = markerDesignRepository.GetById(schedule.Dock.Id);
                dockMarker?.RemoveSchedule(schedule.Id); // Necesitarás agregar este método en DockMarker
            }

            _repository.Clear();
            current = null;
            OnRouteStateChanged?.Invoke(this, current);
        }

        public void RemoveSchedule(int scheduleId) {
            if (_repository.TryGetValue(scheduleId, out var schedule)) {
                var dockMarker = markerDesignRepository.GetById(schedule.Dock.Id);
                dockMarker?.RemoveSchedule(scheduleId);
                _repository.Remove(scheduleId);
            }
        }

        public async Task LoadRoute(int routeId) {
            ClearCurrentRoute();
            await routeService
                .SpringFind(routeId)
                .Ok(x => { 
                    current = x;
                })
                .RunAsync();
            if(current != null) 
                await this.LoadRoute(current);

        }

        public async Task LoadRoute(Models.Classic.Route data) {
            ClearCurrentRoute();
            current = data;

            if (current != null) {
                OnRouteStateChanged?.Invoke(this, current);
                markerDesignRepository.ToggleRouteMode(true);

                foreach (var m in markerDesignRepository.GetAllMarkers()) {
                    if (m.Shape is DockMarker dockMarker) {
                        dockMarker.OnManageSchedulesRequested -= DockMarker_OnManageSchedulesRequested; // Necesitarás este evento en DockMarker
                        dockMarker.OnManageSchedulesRequested += DockMarker_OnManageSchedulesRequested;
                    }
                }

                await DownloadSchedules();
            }
        }

        public bool NeedsUpdate(Schedule schedule) {
            if (_repository.TryGetValue(schedule.Id, out var existing)) {
                return true; // return existing.UpdatedAt != schedule.UpdatedAt;
            }
            return true;
        }

        public void AddOrUpdate(Schedule schedule) {
            if (!NeedsUpdate(schedule)) return;

            _repository[schedule.Id] = schedule;

            var dockMarker = markerDesignRepository.GetById(schedule.Dock.Id);
            if (dockMarker != null) {
                Debug.WriteLine($"Schedule #{schedule.Id} en AddOrUpdate.");
                dockMarker.AddOrUpdateSchedule(schedule); // Necesitarás este método en DockMarker
            }
        }

        private void DockMarker_OnManageSchedulesRequested(object? sender, Models.Classic.Dock e) {
            if (current == null) return;
            Window window = Application.Current.MainWindow;
            if (window is MainWindow mainWindow) {
                var panel = new DockScheduleManager(e, current, routeService, markerDesignRepository);

                mainWindow.R1PanelContent.Content = panel;
                mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                mainWindow.UpdatePanelsLayout();
            }
        }

        public async Task DownloadSchedules() {
            if (current == null) return;
            await routeService
                .SpringGetSchedules(current.Id)
                .Ok(list => {
                    foreach (var schedule in list.Content) {
                        AddOrUpdate(schedule);
                    }
                })
                .RunAsync();
        }
    }
}
