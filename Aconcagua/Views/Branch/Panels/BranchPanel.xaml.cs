using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Branch.Tabs;
using Aconcagua.Views.Branch.Windows;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Shared;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Branch.Panels {
    /// <summary>
    /// Interaction logic for BranchPanel.xaml
    /// </summary>
    public partial class BranchPanel : UserControl {

        private readonly BranchService _branchService = Aconcagua.App.ServiceProvider.GetService<BranchService>()!;
        //private readonly StatusLogger w;
        private readonly TaskQueueService _tqs = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly MainTabService mainTabService = Aconcagua.App.ServiceProvider.GetService<MainTabService>()!;

        private readonly Paginator<Models.Classic.Branch> paginator;
        public BranchPanel() {
            InitializeComponent();

            this.paginator = new Paginator<Models.Classic.Branch>().Loader(async (page, size) => {
                var p = new Page<Models.Classic.Branch>();
                await _tqs.RunTaskAsync($"Cargando ramales (Página {page})", async (progress, token) => {
                    await _branchService
                        .Page(page, size)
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

        private void LstItineraries_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e) {

        }

        private void MIDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Branch selected) {
                Delete(selected);
            }
        }

        private void MIEdit_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Branch selected) {
                Edit(selected);
            }
        }

        private async Task Delete(Models.Classic.Branch selected) {
            var confirmacion = MessageBox.Show(
                    $"¿Eliminar el ramal '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes) {
                await _tqs.RunTaskAsync($"Eliminando ramal #{selected.Id}", async (progress, token) => {
                    await _branchService
                        .Delete(selected.Id)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(s => {
                            if (LstItineraries.ItemsSource is List<Models.Classic.Branch> listaActual) {
                                listaActual.Remove(selected);
                                LstItineraries.Items.Refresh();
                            }
                            progress.Report(100);
                            MessageBox.Show("Ramal eliminado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        })
                        .RunAsync();
                });
            }
        }

        private void Edit(Models.Classic.Branch selected) {
            Debug.WriteLine($"MenuItemEdit: selected id is {selected.Id}");
            var window = new BranchEditionWindow(selected.Id) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };
            if (window.ShowDialog() == true) {
                var nuevoItinerario = window.File;
                if (nuevoItinerario == null) {
                    // w.Log("No se modificó el itinerario. ");
                    return;
                }
                // w.Log($"Itinerario '{nuevoItinerario.Name}' modificado con éxito.");
            }
        }

        private void MIOpenNewTab_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Branch selected) {
                var tab = new BranchTab(selected.Id);
                mainTabService.OpenTab($"Ramal {selected.Name}", tab);
            }
        }
    }
}
