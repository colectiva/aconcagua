using Aconcagua.Services;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;

namespace Aconcagua.Helpers {
    public class MarkerDesignRepository {
        private readonly Dictionary<int, GMapMarker> _activeMarkers = new();
        private readonly GMapControl _mapControl;
        private readonly DockService _dockService;
        private readonly StatusLogger s;

        public event Action<DockMarker> OnItineraryCreationRequested; 
        public event Action<Models.Dock> OnCalculateTripOriginSelected;
        public event Action<Models.Dock> OnDockLeftClicked;

        public MarkerDesignRepository(GMapControl mapControl, DockService dockService, StatusLogger statusLogger) {
            _mapControl = mapControl;
            _dockService = dockService;
            s = statusLogger;
        }

        public async Task RefreshDocks() {
            s.Log("Actualizando muelles...");
            var docks = await _dockService.GetDocksAsync();
            foreach (var dock in docks) {
                AddOrUpdate(dock);
            }
            s.Log("Carga completa.");
        }

        public Dictionary<int, GMapMarker>.ValueCollection GetAllMarkers() {
            return _activeMarkers.Values;
        }

        public void ToggleItineraryMode(bool isActive) {
            foreach (var marker in _activeMarkers.Values) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.SetItineraryMode(isActive);
                }
            }
        }

        public void ToggleRouteMode(bool isActive) {
            foreach (var marker in _activeMarkers.Values) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.SetRouteMode(isActive);
                }
            }
        }

        public DockMarker? GetById(int dockId) {
            if (_activeMarkers.TryGetValue(dockId, out var marker)) {
                return marker.Shape as DockMarker;
            }
            return null;
        }

        public void Find(int id, Action<DockMarker> action) {
            var marker = GetById(id);
            if (marker != null) {
                action(marker);
            }
        }


        public DockMarker? AddOrUpdate(Models.Dock dock) {
            if (!NeedsUpdate(dock)) return null;
            Remove(dock.Id);
            Window window = Application.Current.MainWindow;
            var markerControl = new DockMarker(dock, _dockService);
            var marker = new GMapMarker(dock.Position) {
                Shape = markerControl,
                Offset = new System.Windows.Point(-6, -6)
            };
            markerControl.OnEditRequested += async (_s, selectedDock) => {
                var editWindow = new DockEditWindow(selectedDock, _dockService) {
                    Owner = window
                };
                bool? result = editWindow.ShowDialog();
                if (result == true) {
                    Remove(selectedDock.Id);
                    s.Log("Muelle editado correctamente.");
                    await RefreshDocks();
                }
            };
            markerControl.OnDeleteRequested += async (_s, selectedDock) => {
                var confirmDialog = new DockConfirmDeletionWindow(selectedDock) {
                    Owner = window
                };
                if (confirmDialog.ShowDialog() == true) {
                    var res = await _dockService.deleteAsync(selectedDock.Id);
                    if (res == true) {
                        Remove(selectedDock.Id);
                        s.Log("Muelle eliminado correctamente.");
                    } else {
                        s.Log("Hubo un error al eliminar el muelle. Intente nuevamente.");
                    }
                }
            };
            markerControl.OnItineraryCreationRequested += (_s, selectedDock) => {
                OnItineraryCreationRequested?.Invoke(markerControl);
            };
            markerControl.OnCalculateTripRequested += (_s, selectedDock) => {
                OnCalculateTripOriginSelected?.Invoke(selectedDock);
            };

            markerControl.OnDockLeftClicked += (_s, selectedDock) => {
                OnDockLeftClicked?.Invoke(selectedDock);
            };
            _mapControl.Markers.Add(marker);
            _activeMarkers[dock.Id] = marker;
            return markerControl;
        }

        public void Remove(int dockId) {
            if (_activeMarkers.TryGetValue(dockId, out var marker)) {
                _mapControl.Markers.Remove(marker);
                _activeMarkers.Remove(dockId);
            }
        }

        public bool NeedsUpdate(Models.Dock downloadedDock) {
            if (!_activeMarkers.TryGetValue(downloadedDock.Id, out var existingMarker))
                return true;

            if (existingMarker.Shape is DockMarker dockMarker) {
                return dockMarker.DockData.UpdatedAt != downloadedDock.UpdatedAt;
            }

            return true;
        }

        public bool Contains(int dockId) => _activeMarkers.ContainsKey(dockId);

        public void Clear() {
            _mapControl.Markers.Clear();
            _activeMarkers.Clear();
            s.Log("Todos los muelles han sido eliminados del mapa.");
        }

    }
}
