using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for ItineraryListWindow.xaml
    /// </summary>
    public partial class ItineraryListWindow : UserControl {

        private readonly ItineraryService _itineraryService;
        private readonly ItineraryLocalRepository itineraryLocalRepository;
        //private readonly StatusLogger w;
        private readonly TaskQueueService _tqs = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        private readonly Paginator<Models.Classic.Itinerary> paginator;

        public ItineraryListWindow() {
            InitializeComponent();
            _itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;

            // w = statusLogger;
            this.itineraryLocalRepository = Aconcagua.App.ServiceProvider.GetService<ItineraryLocalRepository>()!;

            this.paginator = new Paginator<Models.Classic.Itinerary>().Loader(async (page, size) => {
                var p = new Page<Models.Classic.Itinerary>();
                await _tqs.RunTaskAsync($"Cargando itinerarios (Página {page})", async (progress, token) => {
                    await _itineraryService
                        .SpringPage(page, size)
                        .Debug()
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(c => {
                            p = c;
                        })
                        .RunAsync();
                });
                return p;
            });
            MainPaginatorControl.Paginator = this.paginator;
            LstItineraries.ItemsSource = paginator.Items;
            CargarItinerarios();
        }

        private async void CargarItinerarios() {
            await paginator.Load();
        }

        private async void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstItineraries.SelectedItem is Models.Classic.Itinerary seleccionado) {
                //w.Log($"Seleccionado: {seleccionado.Name} (ID: {seleccionado.Id})");
                await itineraryLocalRepository.LoadItinerary(seleccionado);
                // propertiesView.Visibility = Visibility.Visible;
                // propertiesView.Load(seleccionado);
            }
            return;
        }

        private void Edit(Models.Classic.Itinerary selected) {
            Debug.WriteLine($"MenuItemEdit: selected id is {selected.Id}");
            var window = new CreateItineraryWindow(selected.Id) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            if (window.ShowDialog() == true) {
                var nuevoItinerario = window.CreatedItinerary;
                if (nuevoItinerario == null) {
                    // w.Log("No se modificó el itinerario. ");
                    return;
                }
                // w.Log($"Itinerario '{nuevoItinerario.Name}' modificado con éxito.");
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
                await _tqs.RunTaskAsync($"Eliminando itinerario #{selected.Id}", async (progress, token) => { 
                    await _itineraryService
                        .SpringDelete(selected.Id)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(s => {
                            if (LstItineraries.ItemsSource is List<Models.Classic.Itinerary> listaActual) {
                                listaActual.Remove(selected);
                                LstItineraries.Items.Refresh();
                                itineraryLocalRepository.ClearCurrentItinerary();
                            }
                            MessageBox.Show("Itinerario eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        })
                        .RunAsync();
                });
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

            if (Window.GetWindow(this) is MainWindow mainWindow) {
                var panel = new ItineraryPropertiesView();

                panel.Load(current);

                mainWindow.R1PanelContent.Content = panel;
                mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                mainWindow.UpdatePanelsLayout();
            }
        }

        private void PanelHeader_Close(object sender, RoutedEventArgs e) {

        }
    }
}
