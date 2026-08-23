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
        private readonly ItineraryLocalRepository itineraryLocalRepository;
        private readonly StatusLogger w;

        public ItineraryListWindow(ItineraryService itineraryService, StatusLogger statusLogger, ItineraryLocalRepository itineraryLocalRepository) {
            InitializeComponent();
            _itineraryService = itineraryService;
            w = statusLogger;
            this.itineraryLocalRepository = itineraryLocalRepository;
            CargarItinerarios();
        }

        private async void CargarItinerarios() {
            await _itineraryService
                .SpringList()
                .Ok(data => {
                    LstItineraries.ItemsSource = data.Content;
                })
                .FatalError(ErrorHandler.Detailed())
                .RunAsync();
        }

        private async void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstItineraries.SelectedItem is Models.Itinerary seleccionado) {
                w.Log($"Seleccionado: {seleccionado.Name} (ID: {seleccionado.Id})");
                propertiesView.Visibility = Visibility.Visible;
                propertiesView.Load(seleccionado);
                await itineraryLocalRepository.LoadItinerary(seleccionado);
            }
            return;
        }

        private void Edit(Models.Itinerary selected) {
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

        private void MenuItemEdit_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Itinerary selected) {
                Edit(selected);
            }
        }

        private async Task Delete(Models.Itinerary selected) {
            var confirmacion = MessageBox.Show(
                    $"¿Eliminar el itinerario '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes) {
                await _itineraryService
                    .SpringDelete(selected.Id)
                    .Ok(s => {
                        if (LstItineraries.ItemsSource is List<Models.Itinerary> listaActual) {
                            listaActual.Remove(selected);
                            LstItineraries.Items.Refresh();
                            itineraryLocalRepository.ClearCurrentItinerary();
                        }
                        MessageBox.Show("Itinerario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    })
                    .RunAsync();
            }
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Itinerary selected) {
                await Delete(selected);
            }
        }

        private void propertiesView_EditRequested(object sender, EventArgs e) {
            var current = itineraryLocalRepository.current;
            if (current == null) return;
            Edit(current);
        }

        private async void propertiesView_DeleteRequested(object sender, EventArgs e) {
            var current = itineraryLocalRepository.current;
            if (current == null) return;
            await Delete(current);
        }

        private async void propertiesView_ReloadStopoversRequested(object sender, EventArgs e) {
            var current = itineraryLocalRepository.current;
            if (current == null) return;
            await itineraryLocalRepository.DownloadStopovers();

        }
    }
}
