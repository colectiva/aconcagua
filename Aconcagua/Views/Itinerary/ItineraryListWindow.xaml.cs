using Aconcagua.Core.App;
using Aconcagua.Models;
using Aconcagua.Models.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Controls;
using Aconcagua.Views.Route;
using Aconcagua.Views.Shared.Map;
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

        private readonly Paginator<Models.Classic.Itinerary> paginator;

        public ItineraryListWindow(ItineraryService itineraryService, StatusLogger statusLogger, ItineraryLocalRepository itineraryLocalRepository) {
            InitializeComponent();
            _itineraryService = itineraryService;
            w = statusLogger;
            this.itineraryLocalRepository = itineraryLocalRepository;

            this.paginator = new Paginator<Models.Classic.Itinerary>().Loader(async (page, size) => {
                var p = new Page<Models.Classic.Itinerary>();
                await _itineraryService
                    .SpringPage(page, size)
                    .Debug()
                    .Ok(c => {
                        p = c;
                    })
                    .RunAsync();
                return p;
            });
            MainPaginatorControl.Paginator = this.paginator;
            LstItineraries.ItemsSource = paginator.Items;
            CargarItinerarios();
        }

        private async void CargarItinerarios() {
            await paginator.Load();
            /* await _itineraryService
                .SpringList()
                .Ok(data => {
                    LstItineraries.ItemsSource = data.Content;
                })
                .FatalError(ErrorHandler.Detailed())
                .RunAsync(); //*/
        }

        private async void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstItineraries.SelectedItem is Models.Classic.Itinerary seleccionado) {
                w.Log($"Seleccionado: {seleccionado.Name} (ID: {seleccionado.Id})");
                await itineraryLocalRepository.LoadItinerary(seleccionado);
                // propertiesView.Visibility = Visibility.Visible;
                // propertiesView.Load(seleccionado);
            }
            return;
        }

        private void Edit(Models.Classic.Itinerary selected) {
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
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Itinerary selected) {
                Edit(selected);
            }
        }

        private async Task Delete(Models.Classic.Itinerary selected) {
            var confirmacion = MessageBox.Show(
                    $"¿Eliminar el itinerario '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes) {
                await _itineraryService
                    .SpringDelete(selected.Id)
                    .Ok(s => {
                        if (LstItineraries.ItemsSource is List<Models.Classic.Itinerary> listaActual) {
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
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Itinerary selected) {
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

        private async void NextPageBtn_Click(object sender, RoutedEventArgs e) {
            await this.paginator.Next();
        }

        private async void PrevPageBtn_Click(object sender, RoutedEventArgs e) {
            await this.paginator.Previous();

        }

        private async void LastPageBtn_Click(object sender, RoutedEventArgs e) {
            await this.paginator.Last();

        }

        private async void FirstPageBtn_Click(object sender, RoutedEventArgs e) {
            await this.paginator.First();

        }

        private void MenuItem_Click(object sender, RoutedEventArgs e) {

        }

        private void PropertiesItem_Click(object sender, RoutedEventArgs e) {
            var current = itineraryLocalRepository.current;
            if (current == null) return;
            var window = new ItineraryPropertiesWindow(current, _itineraryService) {
                Owner = this,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            window.Show();
        }
    }
}
