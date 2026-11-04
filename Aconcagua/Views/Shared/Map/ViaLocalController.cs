using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Shared.Map {
    public class ViaLocalController {

        private readonly ViaService _viaService;
        private readonly Dictionary<int, Models.Map.Via> _cache = new();

        public Models.Map.Via? Current { get; private set; }
        public event EventHandler<Models.Map.Via?>? StateChanged;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public ViaLocalController() {
            _viaService = Aconcagua.App.ServiceProvider.GetService<ViaService>()!;
        }

        public void Clear() {
            this.Current = null;
            StateChanged?.Invoke(this, null);
        }

        public async Task Load(Models.Map.Via data) {
            if (data == null) return;
            this.Current = data;
            StateChanged?.Invoke(this, data);
        }

        public async Task Load(int id) {
            var via = await GetById(id);
            if (via != null) {
                await this.Load(via);
            }
        }

        public async Task<Models.Map.Via?> GetById(int id) {
            if (id <= 0) return null;
            if (_cache.TryGetValue(id, out var cached)) return cached;

            Models.Map.Via? result = null;
            await tq.RunTaskAsync("Descargando información de vía", async (p, t) => {
                await _viaService
                    .FindById(id)
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(e => {
                        result = e;
                        _cache[id] = e;
                    })
                    .RunAsync();
            });
            return result;
        }

    }
}
