using Aconcagua.Core.App;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Dock;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Shared.Map {
    public class MarkerDesignRepository {

        /// <summary>
        /// Marcadores de muelles
        /// </summary>
        private readonly Dictionary<int, GMapMarker> _activeMarkers = new();

        public bool DocksOnTop { get; private set; } = true;

        public void ToggleLayerPriority() {
            DocksOnTop = !DocksOnTop;
        }

        #region Servicios
        private readonly MapService _mapService;
        private readonly DockService _dockService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        #endregion

        #region Eventos propios
        public event Action<DockMarker> OnItineraryCreationRequested;
        public event Action<DockMarker> OnBranchCreationRequested;
        public event Action<Models.Classic.Dock> OnCalculateTripOriginSelected;
        public event Action<Models.Classic.Dock> OnDockLeftClicked;
        #endregion

        public MarkerDesignRepository() {
            _mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
        }

        #region Itinerarios

        /// <summary>
        /// Cambia el estado del itinerario seleccionado
        /// </summary>
        /// <param name="isActive">¿Hay un itinerario seleccionado?</param>
        public void ToggleItineraryMode(bool isActive) {
            foreach (var marker in _activeMarkers.Values) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.SetItineraryMode(isActive);
                }
            }
        }

        #endregion

        #region Memoria: Muelles

        /// <summary>
        /// Actualiza los muelles en memoria.
        /// </summary>
        /// <returns></returns>
        public async Task RefreshDocks() {
            //s.Log("Actualizando muelles...");

            await tq.RunTaskAsync("Descargando información de muelles", async (p, t) => {
                await _dockService
                .SpringList()
                .Debug()
                .Ok(async (list) => {
                    double tt = list.Content.Count;
                    double c = 0;
                    foreach (var dock in list.Content) {
                        AddOrUpdate(dock);
                        c++;
                        p.Report((int)Math.Round((c / tt) * 100));
                    }
                })
                .RunAsync();
            });
        }

        /// <summary>
        /// Obtener todos los muelles en memoria.
        /// </summary>
        /// <returns>Todos los muelles en memoria.</returns>
        public Dictionary<int, GMapMarker>.ValueCollection GetAllMarkers() {
            return _activeMarkers.Values;
        }

        /// <summary>
        /// Busca un marcador de muelle
        /// </summary>
        /// <param name="dockId">ID del muelle</param>
        /// <returns>Marcador del muelle</returns>
        public DockMarker? GetById(int dockId) {
            if (_activeMarkers.TryGetValue(dockId, out var marker)) {
                return marker.Shape as DockMarker;
            }
            return null;
        }

        /// <summary>
        /// Busca un marcador de muelle y ejecuta una acción
        /// </summary>
        /// <param name="id">ID del muelle</param>
        /// <param name="action">Acción a realizar si se encuentra el marcador. </param>
        public void Find(int id, Action<DockMarker> action) {
            var marker = GetById(id);
            if (marker != null) {
                action(marker);
            }
        }

        public DockMarker? GetOrUpdate(Models.Classic.Dock dock) {
            if (dock == null) return null;
            var d = GetById(dock.Id);
            if (d == null) return AddOrUpdate(dock);
            return d;
        }

        /// <summary>
        /// Añade o actualiza un marcador con datos nuevos
        /// </summary>
        /// <param name="dock">Datos del muelle</param>
        /// <returns>Marcador actualizado o creado.</returns>
        public DockMarker? AddOrUpdate(Models.Classic.Dock dock) {
            if (!NeedsUpdate(dock)) return null;
            Remove(dock.Id);
            Window window = Application.Current.MainWindow;
            var markerControl = new DockMarker(dock);
            var marker = new GMapMarker(dock.Position) {
                Shape = markerControl,
                Offset = new System.Windows.Point(-6, -6),
                ZIndex = DocksOnTop ? 25 : 5
            };
            markerControl.OnEditRequested += async (_s, selectedDock) => {
                var editWindow = new DockEditWindow(selectedDock) {
                    Owner = window
                };
                bool? result = editWindow.ShowDialog();
                if (result == true) {
                    Remove(selectedDock.Id);
                    //s.Log("Muelle editado correctamente.");
                    await RefreshDocks();
                }
            };
            markerControl.OnDeleteRequested += async (_s, selectedDock) => {
                var confirmDialog = new DockConfirmDeletionWindow(selectedDock) {
                    Owner = window
                };
                if (confirmDialog.ShowDialog() == true) {

                    await tq.RunTaskAsync("Eliminando muelle", async (p, t) => {
                        await _dockService
                        .Delete(selectedDock.Id)
                        .Debug().WithCancellation(t).ReportProgress(p)
                        .NoContent(_status => {
                            if (((int)_status) >= 200 || ((int)_status) < 300) {
                                Remove(selectedDock.Id);
                                //s.Log("Muelle eliminado correctamente.");
                            }
                        })
                        .RunAsync();
                    });
                }
            };
            markerControl.OnItineraryCreationRequested += (_s, selectedDock) => {
                OnItineraryCreationRequested?.Invoke(markerControl);
            };
            markerControl.OnBranchCreationRequested += (_s, selectedDock) => {
                OnBranchCreationRequested?.Invoke(markerControl);
            };
            markerControl.OnCalculateTripRequested += (_s, selectedDock) => {
                OnCalculateTripOriginSelected?.Invoke(selectedDock);
            };

            markerControl.OnDockLeftClicked += (_s, selectedDock) => {
                OnDockLeftClicked?.Invoke(selectedDock);
            };
            _mapService.Map.Markers.Add(marker);
            _activeMarkers[dock.Id] = marker;
            return markerControl;
        }

        /// <summary>
        /// Elimina un marcador de muelle de la memoria.
        /// </summary>
        /// <param name="dockId">ID del muelle</param>
        public void Remove(int dockId) {
            if (_activeMarkers.TryGetValue(dockId, out var marker)) {
                _mapService.Map.Markers.Remove(marker);
                _activeMarkers.Remove(dockId);
            }
        }

        /// <summary>
        /// Determina si un marcador necesita actualizarse comparando la información en memoria con la información nueva.
        /// </summary>
        /// <param name="downloadedDock">Datos nuevos</param>
        /// <returns>Si el marcador debe actualizarse o no</returns>
        public bool NeedsUpdate(Models.Classic.Dock downloadedDock) {
            if (!_activeMarkers.TryGetValue(downloadedDock.Id, out var existingMarker))
                return true;

            if (existingMarker.Shape is DockMarker dockMarker) {
                return dockMarker.DockData.UpdatedAt != downloadedDock.UpdatedAt;
            }

            return true;
        }

        /// <summary>
        /// Busca si existe un marcador para el muelle dado.
        /// </summary>
        /// <param name="dockId">ID del muelle</param>
        /// <returns>Si existe marcador para ese muelle.</returns>
        public bool Contains(int dockId) => _activeMarkers.ContainsKey(dockId);

        /// <summary>
        /// Limpiar marcadores de muelles
        /// </summary>
        public void Clear() {
            _mapService.Map.Markers.Clear();
            _activeMarkers.Clear();
            //s.Log("Todos los muelles han sido eliminados del mapa.");
        }

        #endregion

        #region Rutas

        /// <summary>
        /// Cambia el estado de la ruta seleccionada
        /// </summary>
        /// <param name="isActive">¿Hay una ruta seleccionada?</param>
        public void ToggleRouteMode(bool isActive) {
            foreach (var marker in _activeMarkers.Values) {
                if (marker.Shape is DockMarker dockMarker) {
                    dockMarker.SetRouteMode(isActive);
                }
            }
        }

        #endregion

    }
}
