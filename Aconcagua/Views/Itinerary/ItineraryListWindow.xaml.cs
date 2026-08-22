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
                .List()
                .Ok(data => {
                    LstItineraries.ItemsSource = data;
                })
                .FatalError(ErrorHandler.Detailed())
                .RunAsync();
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

        private void Edit(ItineraryDto selected) {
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
            if (sender is MenuItem menuItem && menuItem.DataContext is ItineraryDto selected) {
                Edit(selected);
            }
        }

        private async Task Delete(ItineraryDto selected) {
            var confirmacion = MessageBox.Show(
                    $"¿Eliminar el itinerario '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes) {
                await _itineraryService
                    .Delete(selected.Id)
                    .NoContent(s => {
                        if (LstItineraries.ItemsSource is List<ItineraryDto> listaActual) {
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
            if (sender is MenuItem menuItem && menuItem.DataContext is ItineraryDto selected) {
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
