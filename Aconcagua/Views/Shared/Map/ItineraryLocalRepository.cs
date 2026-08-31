using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Itinerary;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Shared.Map {
    public class ItineraryLocalRepository {

        private readonly ItineraryService itineraryService;
        private readonly MarkerDesignRepository markerDesignRepository;
        private readonly TaskQueueService _tqs = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public Models.Classic.Itinerary? current { get; set; }
        private readonly Dictionary<int, Stopover> _repository = new();

        public event EventHandler<Models.Classic.Itinerary?>? OnItineraryStateChanged;


        public ItineraryLocalRepository() {
            this.itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;
            this.markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;

            this.markerDesignRepository.OnItineraryCreationRequested += MarkerDesignRepository_OnItineraryCreationRequested;
        }

        private async void MarkerDesignRepository_OnItineraryCreationRequested(DockMarker obj) {
            var createWindow = new CreateItineraryWindow(obj.DockData) {
                Owner = Application.Current.MainWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (createWindow.ShowDialog() == true) {
                var nuevoItinerario = createWindow.CreatedItinerary;

                if (nuevoItinerario == null) {
                    // s.Log("No se creó el itinerario. ");
                    return;
                }

                await LoadItinerary(nuevoItinerario);

                // s.Log($"Itinerario '{nuevoItinerario.Name}' creado e iniciado en {dockMarker.DockData.Name}.");
            }
        }

        public void ClearCurrentItinerary() {
            markerDesignRepository.ToggleItineraryMode(false);
            foreach (var stopover in _repository.Values) {
                var dockMarker = markerDesignRepository.GetById(stopover.Dock.Id);
                dockMarker?.RemoveStopover(stopover.Id);
            }
            if(current != null) {

                DockMarker marker = markerDesignRepository.GetById(current.Dock.Id);
                marker.ClearStopovers();
            }
            _repository.Clear();
            current = null;
            OnItineraryStateChanged?.Invoke(this, current);
            //_mos.ClearGroup("itinerary_routes"); // Si estás dibujando líneas
        }

        public void RemoveStopover(int stopoverId) {
            if (_repository.TryGetValue(stopoverId, out var stopover)) {
                // Sacarlo del mapa
                var dockMarker = markerDesignRepository.GetById(stopover.Dock.Id);
                dockMarker?.RemoveStopover(stopoverId);

                // Sacarlo de la memoria
                _repository.Remove(stopoverId);
            }
        }

        // #18: No borrar a pesar de no ser referenciado.
        public async Task LoadItinerary(int itineraryId) {
            ClearCurrentItinerary(); // Borra el anterior si había uno
            await itineraryService
                .SpringFind(itineraryId)
                .Ok(el => {
                    current = el;
                    if (current != null) {
                        markerDesignRepository.ToggleItineraryMode(true);
                        OnItineraryStateChanged?.Invoke(this, current);
                    }
                })
                .RunAsync();
            if(current != null)
                await DownloadStopovers();
        }

        public async Task LoadItinerary(Models.Classic.Itinerary data) {

            ClearCurrentItinerary();
            current = data;
            if (current != null) {
                    OnItineraryStateChanged?.Invoke(this, current);
                    markerDesignRepository.ToggleItineraryMode(true);
                    DockMarker marker = markerDesignRepository.GetById(current.Dock.Id);
                    marker.setFirstStopover();
                    foreach (var m in markerDesignRepository.GetAllMarkers()) {
                        DockMarker dockMarker = m.Shape as DockMarker;
                        dockMarker.OnManageStopoversRequested -= DockMarker_OnManageStopoversRequested;
                        dockMarker.OnManageStopoversRequested += DockMarker_OnManageStopoversRequested;
                    }
            await DownloadStopovers();
            }
        }

        public bool NeedsUpdate(Stopover stopover) {
            if (_repository.TryGetValue(stopover.Id, out var existing)) {
                return true;
                //return existing.UpdatedAt != stopover.UpdatedAt;
            }
            return true;
        }

        public void AddOrUpdate(Stopover stopover) {
            if (!NeedsUpdate(stopover)) return;

            _repository[stopover.Id] = stopover;

            var dockMarker = markerDesignRepository.GetById(stopover.Dock.Id);
            if (dockMarker != null) {
                dockMarker.AddOrUpdateStopover(stopover);
            }
        }

        private void DockMarker_OnManageStopoversRequested(object? sender, Models.Classic.Dock e) {
            if (current == null) return;
            Window window = Application.Current.MainWindow;
            if (window is MainWindow mainWindow) {
                var panel = new DockStopoverManager(e);

                mainWindow.R1PanelContent.Content = panel;
                mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                mainWindow.UpdatePanelsLayout();
            }
        }

        public async Task DownloadStopovers() {
            if (current == null) return;

            await _tqs.RunTaskAsync($"Descargando información de paradas", async (progress, token) => {
                await itineraryService
                    .SpringGetStopovers(current.Id)
                    .WithCancellation(token)
                    .ReportProgress(progress)
                    .Ok(async (list) => {
                        await _tqs.RunTaskAsync($"Renderizando paradas en el mapa", async (p, token) => {
                            double total = list.Count;
                            double processed = 0;
                            foreach (var item in list) {
                                AddOrUpdate(item);
                                processed++;
                                p.Report((int)Math.Round(100 * (processed / total)));
                                await Task.Delay(1);
                            }
                        });
                    })
                    .RunAsync();
            });
        }







    }
}
