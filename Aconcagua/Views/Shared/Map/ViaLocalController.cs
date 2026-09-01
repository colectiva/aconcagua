using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Shared.Map {
    public class ViaLocalController {

        private readonly ViaService _viaService;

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
            await tq.RunTaskAsync("Descargando información de vía", async (p, t) => {
                await _viaService
                    .FindById(id)
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(async (e) => await this.Load(e))
                    .RunAsync();
            });
        }

    }
}
