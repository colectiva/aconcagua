using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map.Impl;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Itinerary;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Shared.Map {
    public class ItineraryLocalRepository {

        private readonly MapOverlayServiceImpl mos;
        private readonly GMapControl mapControl;
        private readonly ItineraryService itineraryService;
        private readonly MarkerDesignRepository markerDesignRepository;
        public Models.Classic.Itinerary? current { get; set; }
        private readonly Dictionary<int, Stopover> _repository = new();

        public event EventHandler<Models.Classic.Itinerary?>? OnItineraryStateChanged;


        public ItineraryLocalRepository(MapOverlayServiceImpl mos, GMapControl mapControl, ItineraryService itineraryService, MarkerDesignRepository markerDesignRepository) {
            this.mos = mos;
            this.mapControl = mapControl;
            this.itineraryService = itineraryService;
            this.markerDesignRepository = markerDesignRepository;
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

            // Buscar el control del muelle en el mapa y pasarle la data
            var dockMarker = markerDesignRepository.GetById(stopover.Dock.Id);
            if (dockMarker != null) {
                dockMarker.AddOrUpdateStopover(stopover);
            }
        }

        private void DockMarker_OnManageStopoversRequested(object? sender, Models.Classic.Dock e) {
            if (current == null) return;
            Window window = Application.Current.MainWindow;
            if (window is MainWindow mainWindow) {
                var panel = new DockStopoverManager(e, current, itineraryService, markerDesignRepository);

                mainWindow.R1PanelContent.Content = panel;
                mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                mainWindow.UpdatePanelsLayout();
            }
        }

        public async Task DownloadStopovers() {
            if (current == null) return;
            await itineraryService
                .SpringGetStopovers(current.Id)
                .Ok(list => list.ForEach(AddOrUpdate))
                .RunAsync();
        }







    }
}
