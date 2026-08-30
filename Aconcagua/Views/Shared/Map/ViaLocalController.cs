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
            await _viaService
                .FindById(id)
                .Ok(async (e) => await this.Load(e))
                .RunAsync();
        }

    }
}
