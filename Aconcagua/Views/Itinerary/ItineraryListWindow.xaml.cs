using Aconcagua.Helpers;
using Aconcagua.Models;
using Aconcagua.Services;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Route;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

        private readonly ItineraryService _itineraryService;
        private readonly GMapControl _mapControl;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly ItineraryLocalRepository itineraryLocalRepository;
        private readonly StatusLogger w;

        public ItineraryListWindow(GMapControl mapControl, MarkerDesignRepository markerDesignRepository, ItineraryService itineraryService, StatusLogger statusLogger, ItineraryLocalRepository itineraryLocalRepository) {
            InitializeComponent();
            _itineraryService = itineraryService;
            _mapControl = mapControl;
            _markerDesignRepository = markerDesignRepository;
            w = statusLogger;
            this.itineraryLocalRepository = itineraryLocalRepository;
            CargarItinerarios();
        }

        private async void CargarItinerarios() {
            List<ItineraryDto> itinerarios = await _itineraryService.list();
            LstItineraries.ItemsSource = itinerarios;
        }

        private async void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstItineraries.SelectedItem is ItineraryDto seleccionado) {
                w.Log($"Seleccionado: {seleccionado.Name} (ID: {seleccionado.Id})");
                propertiesView.Visibility = Visibility.Visible;
                propertiesView.Load(seleccionado);
                await itineraryLocalRepository.LoadItinerary(seleccionado);
            }
            return;
        }

        private void MenuItemEdit_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is ItineraryDto selected) {
                Debug.WriteLine($"MenuItemEdit: selected id is {selected.Id}");
                var window = new CreateItineraryWindow(selected.Id, _itineraryService) {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                if (window.ShowDialog() == true) {
                    var nuevoItinerario = window.CreatedItinerary;

                    if (nuevoItinerario == null) {
                        w.Log("No se modificó el itinerario. ");
                        return;
                    }


                    w.Log($"Itinerario '{nuevoItinerario.Name}' modificado con éxito.");
                }

            }
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is ItineraryDto selected) {
                var confirmacion = MessageBox.Show(
                    $"¿Eliminar el itinerario '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirmacion == MessageBoxResult.Yes) {
                    bool success = await _itineraryService.delete(selected.Id);

                    if (success) {
                        if (LstItineraries.ItemsSource is List<ItineraryDto> listaActual) {
                            listaActual.Remove(selected);
                            LstItineraries.Items.Refresh();
                            itineraryLocalRepository.ClearCurrentItinerary();
                        }
                        MessageBox.Show("Itinerario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);

                    } else {
                        MessageBox.Show("Hubo un error al eliminar el itinerario.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }

                }
            }
        }


    }
}
