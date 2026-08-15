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
        private readonly IDockService _dockService;

        public MarkerDesignRepository(GMapControl mapControl, IDockService dockService) {
            _mapControl = mapControl;
            _dockService = dockService;
        }

        public async Task RefreshDocks() {
            var docks = await _dockService.GetDocksAsync();
            foreach (var dock in docks) {
                AddOrUpdate(dock);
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
            markerControl.OnEditRequested += async (s, selectedDock) => {
                var editWindow = new DockEditWindow(selectedDock, _dockService) {
                    Owner = window
                };
                bool? result = editWindow.ShowDialog();
                if (result == true) {
                    Remove(selectedDock.Id);
                    await RefreshDocks();
                }
            };
            markerControl.OnDeleteRequested += async (s, selectedDock) => {
                var confirmDialog = new DockConfirmDeletionWindow(selectedDock) {
                    Owner = window
                };
                if (confirmDialog.ShowDialog() == true) {
                    var res = await _dockService.deleteAsync(selectedDock.Id);
                    if (res == true) {
                        Remove(selectedDock.Id);

                    } else {
                        // Log("Hubo un error al eliminar el muelle. Intente nuevamente.");
                    }
                }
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
        }

    }
}
