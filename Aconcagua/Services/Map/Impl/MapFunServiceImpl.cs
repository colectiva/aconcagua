using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Map.Impl {
    public class MapFunServiceImpl : MapFunService {

        private readonly DockService _dockService;
        private readonly MapOverlayService _overlayService;
        private readonly MapService _mapService;
        private readonly MarkerDesignRepository _markerDesignRepository;

        public MapFunServiceImpl() {
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            _overlayService = Aconcagua.App.ServiceProvider.GetService<MapOverlayService>()!;
            _mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            _markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
        }

        public async Task findNearbyDocks() {
            // s.Log("Cargando...");
            _overlayService.ClearGroup("nearest_docks");
            await _dockService
                .FindNearestDocks(_mapService.RightClick, 5)
                .Ok(data => {
                    if (data == null || data.Content.Count == 0) {
                        //s.Log("No se encontraron muelles cercanos.");
                        return;
                    }
                    foreach (var dock in data.Content) {
                        _markerDesignRepository.AddOrUpdate(dock);
                        _overlayService.DrawRouteWithDistance("nearest_docks", _mapService.RightClick, dock.Position, dock.Distance.ToString());
                    }
                    // s.Log($"Se trazaron rutas a los {data.Content.Count} muelles más cercanos.");
                })
                .RunAsync();
        }

    }
}
