using Aconcagua.Models;
using Aconcagua.Services;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Itinerary;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Helpers {
    public class ItineraryLocalRepository {

        private readonly MapOverlayService mos;
        private readonly GMapControl mapControl;
        private readonly ItineraryService itineraryService;
        private readonly MarkerDesignRepository markerDesignRepository;
        public ItineraryDto? current { get; set; }
        private readonly Dictionary<int, Stopover> _repository = new();

        public event EventHandler<ItineraryDto?>? OnItineraryStateChanged;


        public ItineraryLocalRepository(MapOverlayService mos, GMapControl mapControl, ItineraryService itineraryService, MarkerDesignRepository markerDesignRepository) {
            this.mos = mos;
            this.mapControl = mapControl;
            this.itineraryService = itineraryService;
            this.markerDesignRepository = markerDesignRepository;
        }

        public void ClearCurrentItinerary() {
            markerDesignRepository.ToggleItineraryMode(false);
            foreach (var stopover in _repository.Values) {
                var dockMarker = markerDesignRepository.GetById(stopover.DockId);
                dockMarker?.RemoveStopover(stopover.Id);
            }
            if(current != null) {

                DockMarker marker = markerDesignRepository.GetById(current.DockId);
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
                var dockMarker = markerDesignRepository.GetById(stopover.DockId);
                dockMarker?.RemoveStopover(stopoverId);

                // Sacarlo de la memoria
                _repository.Remove(stopoverId);
            }
        }

        public async Task LoadItinerary(int itineraryId) {
            ClearCurrentItinerary(); // Borra el anterior si había uno

            current = await itineraryService.findById(itineraryId);
            if (current != null) {
                markerDesignRepository.ToggleItineraryMode(true);
                await DownloadStopovers();
                OnItineraryStateChanged?.Invoke(this, current);
            }
        }

        public async Task LoadItinerary(ItineraryDto data) {
            ClearCurrentItinerary();
            current = data;
            if (current != null) {
                OnItineraryStateChanged?.Invoke(this, current);
                markerDesignRepository.ToggleItineraryMode(true);
                DockMarker marker = markerDesignRepository.GetById(current.DockId);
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
                return existing.UpdatedAt != stopover.UpdatedAt;
            }
            return true;
        }

        public void AddOrUpdate(Stopover stopover) {
            if (!NeedsUpdate(stopover)) return;

            _repository[stopover.Id] = stopover;

            // Buscar el control del muelle en el mapa y pasarle la data
            var dockMarker = markerDesignRepository.GetById(stopover.DockId);
            if (dockMarker != null) {
                Debug.WriteLine($"Stopover #{stopover.Id} en AddOrUpdate. ");
                dockMarker.AddOrUpdateStopover(stopover);
            }
        }

        private void DockMarker_OnManageStopoversRequested(object? sender, Models.Dock e) {
            if (current == null) return;
            Window window = Application.Current.MainWindow;
            var managerWindow = new DockStopoverManager(e, current, itineraryService, markerDesignRepository) {
                Owner = window
            };
            managerWindow.ShowDialog();
        }

        public async Task DownloadStopovers() {
            if (current == null) return;

            var stopovers = await itineraryService.list(current.Id);
            Debug.WriteLine($"Lista descargada. Items: {stopovers.Count}");
            foreach (var stopover in stopovers) {
                AddOrUpdate(stopover);
            }
        }







    }
}
