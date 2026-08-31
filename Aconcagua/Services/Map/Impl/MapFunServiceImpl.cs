using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Input;

namespace Aconcagua.Services.Map.Impl {
    public class MapFunServiceImpl : MapFunService {

        private readonly DockService _dockService;
        private readonly MapOverlayService _overlayService;
        private readonly MapService _mapService;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;


        private Models.Classic.Dock? _pendingTripOrigin = null;

        public MapFunServiceImpl() {
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            _overlayService = Aconcagua.App.ServiceProvider.GetService<MapOverlayService>()!;
            _mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            _markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;

            _markerDesignRepository.OnCalculateTripOriginSelected += SelectOriginOfTrip;
            _markerDesignRepository.OnDockLeftClicked += SelectDestinationOfTrip;
        }


        private void SelectOriginOfTrip(Models.Classic.Dock originDock) {
            _pendingTripOrigin = originDock;
            _mapService.Map.Cursor = Cursors.Cross;
            // s.Log($"Origen: {originDock.Name}. Haz clic izquierdo en el muelle de destino.");
        }

        private void SelectDestinationOfTrip(Models.Classic.Dock destinationDock) {
            if (_pendingTripOrigin != null) {

                if (_pendingTripOrigin.Id == destinationDock.Id) {
                    // s.Log("El destino no puede ser igual al origen. Seleccione otro muelle.");
                    return;
                }

                // s.Log($"Calculando viaje desde {_pendingTripOrigin.Name} hasta {destinationDock.Name}...");

                var nextTripWindow = new Aconcagua.Views.Query.NextTripWindow(_pendingTripOrigin, destinationDock) {
                    Owner = App.Current.MainWindow,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                nextTripWindow.Show();

                _pendingTripOrigin = null;
                _mapService.Map.Cursor = Cursors.Arrow;
            }
        }

        public async Task findNearbyDocks() {
            // s.Log("Cargando...");

            await tq.RunTaskAsync($"Limpiando capa", async (progress, token) => {
                _overlayService.ClearGroup("nearest_docks");
                progress.Report(100);
            });
            await tq.RunTaskAsync($"Ubicando muelles cercanos", async (progress, token) => {
                await _dockService
                    .FindNearestDocks(_mapService.RightClick, 5)
                    .WithCancellation(token).ReportProgress(progress)
                    .Ok(data => {
                        Task.Delay(1);
                        if (data == null || data.Content.Count == 0) {
                            //s.Log("No se encontraron muelles cercanos.");
                            return;
                        }
                        foreach (var dock in data.Content) {
                            _markerDesignRepository.AddOrUpdate(dock);
                            _overlayService.DrawRouteWithDistance("nearest_docks", _mapService.RightClick, dock.Position, dock.Distance.ToString());
                        }
                        progress.Report(100);
                        Task.Delay(1);
                        // s.Log($"Se trazaron rutas a los {data.Content.Count} muelles más cercanos.");
                    })
                    .RunAsync();
            });
        }

    }
}
