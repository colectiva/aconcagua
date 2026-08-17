using Aconcagua.Helpers;
using Aconcagua.Services;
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

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RouteListWindow.xaml
    /// </summary>
    public partial class RouteListWindow : Window {
        private readonly CompanyService _companyService;
        private readonly RouteService _routeService;
        private readonly GMapControl _mapControl;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly RouteLocalRepository _routeLocalRepository;
        private readonly StatusLogger w;

        public RouteListWindow(GMapControl mapControl, MarkerDesignRepository markerDesignRepository, RouteService routeService, StatusLogger statusLogger, RouteLocalRepository routeLocalRepository, CompanyService companyService) {
            InitializeComponent();
            _companyService = companyService;
            _routeService = routeService;
            _mapControl = mapControl;
            _markerDesignRepository = markerDesignRepository;
            w = statusLogger;
            _routeLocalRepository = routeLocalRepository;

            CargarRutas();
        }

        private async void CargarRutas() {
            List<Models.Route> rutas = await _routeService.List();
            LstRoutes.ItemsSource = rutas;
        }

        private async void LstRoutes_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstRoutes.SelectedItem is Models.Route seleccionado) {
                w.Log($"Ruta seleccionada: #{seleccionado.Id}");
                routePropertiesView.Visibility = Visibility.Visible;
                routePropertiesView.Load(seleccionado);
                await _routeLocalRepository.LoadRoute(seleccionado);
            }
        }

        private void MenuItemEdit_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Route selected) {
                Debug.WriteLine($"MenuItemEdit (Ruta): selected id is {selected.Id}");

                // Asume la existencia de CreateRouteWindow de forma análoga a CreateItineraryWindow
                var window = new RouteEditWindow(selected, _routeService, _companyService) {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };

                if (window.ShowDialog() == true) {
                    var nuevaRuta = window.File; // Asume que tendrás esta propiedad en tu ventana

                    if (nuevaRuta == null) {
                        w.Log("No se modificó la ruta.");
                        return;
                    }

                    w.Log($"Ruta #{nuevaRuta.Id} modificada con éxito.");

                }
            } // */
        }

        private async void MenuItemDelete_Click(object sender, RoutedEventArgs e) {
            if (sender is MenuItem menuItem && menuItem.DataContext is Models.Route selected) {
                var confirmacion = MessageBox.Show(
                    $"¿Eliminar la ruta #{selected.Id}?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirmacion == MessageBoxResult.Yes) {
                    bool success = await _routeService.Delete(selected.Id);

                    if (success) {
                        if (LstRoutes.ItemsSource is List<Models.Route> listaActual) {
                            listaActual.Remove(selected);
                            LstRoutes.Items.Refresh();

                            // Limpia el repositorio si la ruta eliminada es la que estaba activa
                            if (_routeLocalRepository.current?.Id == selected.Id) {
                                _routeLocalRepository.ClearCurrentRoute();
                            }
                        }
                        MessageBox.Show("Ruta eliminada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    } else {
                        MessageBox.Show("Hubo un error al eliminar la ruta.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    }
                }
            }
        }
    }
}
