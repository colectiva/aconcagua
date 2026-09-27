using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic.Hydrology;
using Aconcagua.Services.Map;
using Aconcagua.Views.Tide.Controls;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Shared.Map.Impl {
    public class NetworkStationLocalManagerImpl : NetworkStationLocalManager {
        private readonly Dictionary<long, GMapMarker> _activeMarkers = new();

        private readonly MapService _mapService;
        private readonly NetworkStationService _stationService;
        private readonly TaskQueueService _tq;

        public NetworkStationLocalManagerImpl() {
            _mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            _stationService = Aconcagua.App.ServiceProvider.GetService<NetworkStationService>()!;
            _tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        }

        [Obsolete]
        public async Task RefreshStations() {
            await _tq.RunTaskAsync("Descargando estaciones hidrológicas", async (p, t) => {
                await _stationService
                .SearchSync(1,10)
                .Debug().WithCancellation(t)
                .Ok(page => {
                    double total = page.Content.Count;
                    double current = 0;

                    Aconcagua.App.Current.Dispatcher.Invoke(() => {
                        foreach (var station in page.Content) {
                            AddOrUpdate(station);
                            current++;
                            p.Report((int)Math.Round((current / total) * 100));
                        }
                    });
                })
                .RunAsync();
            });
        }

        public NetworkStationMarker? AddOrUpdate(NetworkStation station) {
            if (station == null) return null;

            Remove(station.Id);

            var markerControl = new NetworkStationMarker(station);
            var marker = new GMapMarker(station.Position) {
                Shape = markerControl,
                Offset = new System.Windows.Point(-7, -7),
                ZIndex = 25
            };

            _mapService.Map.Markers.Add(marker);
            _activeMarkers[station.Id] = marker;

            return markerControl;
        }

        public NetworkStationMarker? GetById(long id) {
            if (_activeMarkers.TryGetValue(id, out var marker)) {
                return marker.Shape as NetworkStationMarker;
            }
            return null;
        }

        public void Remove(long id) {
            if (_activeMarkers.TryGetValue(id, out var marker)) {
                _mapService.Map.Markers.Remove(marker);
                _activeMarkers.Remove(id);
            }
        }

        public void Clear() {
            foreach (var marker in _activeMarkers.Values) {
                _mapService.Map.Markers.Remove(marker);
            }
            _activeMarkers.Clear();
        }
    }
}
