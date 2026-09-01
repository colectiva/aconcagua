using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map.Impl;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Route;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;

namespace Aconcagua.Views.Shared.Map {
    public class RouteLocalRepository {

        private readonly RouteService routeService;
        private readonly MarkerDesignRepository markerDesignRepository;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public Models.Classic.Route? current { get; set; }
        private readonly Dictionary<int, Schedule> _repository = new();

        public event EventHandler<Models.Classic.Route?>? OnRouteStateChanged;

        public RouteLocalRepository() {
            this.routeService = Aconcagua.App.ServiceProvider.GetService<RouteService>()!;
            this.markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
        }

        public void ClearCurrentRoute() {
            markerDesignRepository.ToggleRouteMode(false); 

            foreach (var schedule in _repository.Values) {
                var dockMarker = markerDesignRepository.GetOrUpdate(schedule.Dock);
                dockMarker?.RemoveSchedule(schedule.Id);
            }

            _repository.Clear();
            current = null;
            OnRouteStateChanged?.Invoke(this, current);
        }

        public void RemoveSchedule(int scheduleId) {
            if (_repository.TryGetValue(scheduleId, out var schedule)) {
                var dockMarker = markerDesignRepository.GetOrUpdate(schedule.Dock);
                dockMarker?.RemoveSchedule(scheduleId);
                _repository.Remove(scheduleId);
            }
        }

        public async Task LoadRoute(int routeId) {
            ClearCurrentRoute();

            await tq.RunTaskAsync("Descargando información de recorrido", async (p, t) => {
                await routeService
                .SpringFind(routeId)
                .Ok(x => {
                    current = x;
                })
                .RunAsync();
            });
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
                        dockMarker.OnManageSchedulesRequested -= DockMarker_OnManageSchedulesRequested; 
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

            var dockMarker = markerDesignRepository.GetOrUpdate(schedule.Dock);
            if (dockMarker != null) {
                Debug.WriteLine($"Schedule #{schedule.Id} en AddOrUpdate.");
                dockMarker.AddOrUpdateSchedule(schedule); 
            }
        }

        private void DockMarker_OnManageSchedulesRequested(object? sender, Models.Classic.Dock e) {
            if (current == null) return;
            Window window = Application.Current.MainWindow;
            if (window is MainWindow mainWindow) {
                var panel = new DockScheduleManager(e);

                mainWindow.R1PanelContent.Content = panel;
                mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                mainWindow.UpdatePanelsLayout();
            }
        }

        public async Task DownloadSchedules() {
            if (current == null) return;

            await tq.RunTaskAsync("Descargando información de horarios", async (p, t) => {
                await routeService
                .SpringGetSchedules(current.Id)
                .Ok(async (list) => {
                    double tt = list.Content.Count;
                    double c = 0;
                    await tq.RunTaskAsync("Descargando información de horarios", async (p1, t1) => {
                        foreach (var schedule in list.Content) {
                            AddOrUpdate(schedule);
                            c++;
                            p1.Report((int)Math.Round((c / tt) * 100));
                            await Task.Delay(1);
                        }
                    });
                })
                .RunAsync();
            });
        }
    }
}
