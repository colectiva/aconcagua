using Aconcagua.Core.App;
using Aconcagua.Models;
using Aconcagua.Models.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Shared.Map;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections;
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

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RouteListWindow.xaml
    /// </summary>
    public partial class RouteListWindow : UserControl {
        private readonly CompanyService _companyService;
        private readonly RouteService _routeService;
        private readonly GMapControl _mapControl;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly RouteLocalRepository _routeLocalRepository;
        private readonly StatusLogger w;

        private readonly Paginator<Models.Classic.Route> paginator;

        public RouteListWindow(GMapControl mapControl, MarkerDesignRepository markerDesignRepository, RouteService routeService, StatusLogger statusLogger, RouteLocalRepository routeLocalRepository, CompanyService companyService) {
            InitializeComponent();
            _companyService = companyService;
            _routeService = routeService;
            _mapControl = mapControl;
            _markerDesignRepository = markerDesignRepository;
            w = statusLogger;
            _routeLocalRepository = routeLocalRepository;
            paginator = new Paginator<Models.Classic.Route>()
                .Loader(async (page, size) => {
                    var p = new Page<Models.Classic.Route>();
                    await _routeService
                        .SpringPage(page, size)
                        .Debug()
                        .Ok(c => { p = c; })
                        .RunAsync();
                    return p;
                });
            LstRoutes.ItemsSource = paginator.Items;
            MainPaginatorControl.Paginator = this.paginator;
            CargarRutas();
        }

        private async void CargarRutas() {
            await this.paginator.Load();
            /* await _routeService
                .SpringList()
                .Debug()
                .Ok(list => {
                    LstRoutes.ItemsSource = list.Content;
                })
                .RunAsync(); // */
        }

        private void openProps() {

            if (LstRoutes.SelectedItem is Models.Classic.Route selected) {
                if (Window.GetWindow(this) is MainWindow mainWindow) {
                    var panel = new RoutePropertiesView();

                    panel.Load(selected);

                    mainWindow.R1PanelContent.Content = panel;
                    mainWindow.R1PanelContainer.Visibility = Visibility.Visible;
                    mainWindow.UpdatePanelsLayout();
                }
            }
        }

        private async void LstRoutes_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstRoutes.SelectedItem is Models.Classic.Route seleccionado){
                await _routeLocalRepository.LoadRoute(seleccionado);
            }
            /* if (LstRoutes.SelectedItem is Models.Route seleccionado) {
                w.Log($"Ruta seleccionada: #{seleccionado.Id}");
                routePropertiesView.Visibility = Visibility.Visible;
                routePropertiesView.Load(seleccionado);
            } //*/
        }

        private void Edit(Models.Classic.Route selected) {
            var window = new RouteEditWindow(selected, _routeService, _companyService) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (window.ShowDialog() == true) {
                var nuevaRuta = window.File;

                if (nuevaRuta == null) {
                    w.Log("No se modificó la ruta.");
                    return;
                }

                w.Log($"Ruta #{nuevaRuta.Id} modificada con éxito.");

            }
        }

        private async Task Delete(Models.Classic.Route selected) {
            var confirmacion = MessageBox.Show(
                    $"¿Eliminar la ruta #{selected.Id}?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

            if (confirmacion == MessageBoxResult.Yes) {
                await _routeService
                    .SpringDelete(selected.Id)
                    .Ok(x => {
                        if (LstRoutes.ItemsSource is List<Models.Classic.Route> listaActual) {
                            listaActual.Remove(selected);
                            LstRoutes.Items.Refresh();
                            if (_routeLocalRepository.current?.Id == selected.Id) {
                                _routeLocalRepository.ClearCurrentRoute();
                            }
                        }
                        MessageBox.Show("Ruta eliminada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    })
                    .RunAsync();
            }
        }

        private void MenuItemEdit_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Route selected) {
                Debug.WriteLine($"MenuItemEdit (Ruta): selected id is {selected.Id}");
                Edit(selected);
                
            } // */
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Classic.Route selected) {
                await Delete(selected);
            }
        }

        private void routePropertiesView_EditRequested(object sender, EventArgs e) {
            var selected = _routeLocalRepository.current;
            if (selected == null) return;
            Edit(selected);

        }

        private async void routePropertiesView_DeleteRequested(object sender, EventArgs e) {
            var selected = _routeLocalRepository.current;
            if (selected == null) return;
            await Delete(selected);
        }

        private async void routePropertiesView_ReloadSchedulesRequested(object sender, EventArgs e) {
            var selected = _routeLocalRepository.current;
            if (selected == null) return;
            await _routeLocalRepository.DownloadSchedules();
        }

        private void PropertiesItem_Click(object sender, RoutedEventArgs e) {
            openProps();
        }
    }
}
