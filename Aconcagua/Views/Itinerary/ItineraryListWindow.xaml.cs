using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for ItineraryListWindow.xaml
    /// </summary>
    public partial class ItineraryListWindow : Window {

        private readonly IItineraryService _itineraryService;
        private readonly GMapControl _mapControl;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly StatusLogger w;

        public ItineraryListWindow(GMapControl mapControl, MarkerDesignRepository markerDesignRepository, IItineraryService itineraryService, StatusLogger statusLogger) {
            InitializeComponent();
            _itineraryService = itineraryService;
            _mapControl = mapControl;
            _markerDesignRepository = markerDesignRepository;
            w = statusLogger;
            CargarItinerarios();
        }

        private async void CargarItinerarios() {
            // Llamada a tu servicio
            List<ItineraryDto> itinerarios = await _itineraryService.list();

            // Asignar al ListBox
            LstItineraries.ItemsSource = itinerarios;
        }

        // Evento al hacer clic o seleccionar un elemento
        private void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstItineraries.SelectedItem is ItineraryDto seleccionado) {
                // 'seleccionado' contiene el objeto ItineraryDto cliqueado
                w.Log($"Seleccionado: {seleccionado.Name} (ID: {seleccionado.Id})");
                var dock = _markerDesignRepository.GetById(seleccionado.DockId);
                if (dock != null) {
                    // Centrar el mapa en la posición del muelle
                    w.Log($"Muelle inicial: {dock.DockData.Name} (ID: {dock.DockData.Id})");
                    _mapControl.Position = dock.DockData.Position;
                    _mapControl.Zoom = 15; // Ajusta el nivel de zoom según sea necesario
                } else {
                    w.Log($"No se encontró el muelle con ID: {seleccionado.DockId}");
                }

            }
        }
    }
}
