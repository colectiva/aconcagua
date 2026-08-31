using Aconcagua.Services.Api;
using GMap.NET.MapProviders;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Aconcagua.Views.Shared.Map {
    [Obsolete]
    public class BaseMapController : INotifyPropertyChanged {

        private GMapControl MapControl;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private GMapProvider _mapProvider = GMapProviders.BingSatelliteMap;
        public GMapProvider TileProvider {
            get { return _mapProvider; }
            set {
                if (_mapProvider == value)
                    return;
                _mapProvider = value; 
                OnPropertyChanged();
                UpdateTile();
            }
        }

        public double Zoom {
            get { return this.MapControl.Zoom; }
            set {
                this.MapControl?.Zoom = value;
                OnPropertyChanged();
            }
        }

        public BaseMapController(GMapControl control) {
            this.MapControl = control;
        }

        public void UpdateTile() {
            if (_mapProvider != null) {
                this.MapControl.MapProvider = TileProvider;
            }
        }
        


    }
}
