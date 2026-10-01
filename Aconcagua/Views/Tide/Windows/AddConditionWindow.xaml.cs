using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Tide.Windows {
    /// <summary>
    /// Interaction logic for AddConditionWindow.xaml
    /// </summary>
    public partial class AddConditionWindow : Window {
        private readonly Models.Classic.Route _route;
        private readonly RouteService _routeService;

        public RouteCondition? CreatedCondition { get; private set; }


        public AddConditionWindow(Models.Classic.Route route) {

            InitializeComponent();

            _route = route;

            _routeService =
                Aconcagua.App.ServiceProvider.GetRequiredService<RouteService>()!;
        }


        private async void AddButton_Click(
            object sender,
            RoutedEventArgs e) {

            if (StationSelector.SelectedStation == null) {
                MessageBox.Show(
                    "Debe seleccionar una estación hidrológica.",
                    "Datos incompletos",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            if (!double.TryParse(
                    TxtMinLevel.Text,
                    NumberStyles.Float,
                    CultureInfo.CurrentCulture,
                    out double minLevel)) {

                MessageBox.Show(
                    "El nivel mínimo no es válido.",
                    "Dato inválido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                TxtMinLevel.Focus();
                return;
            }


            if (!double.TryParse(
                    TxtMaxLevel.Text,
                    NumberStyles.Float,
                    CultureInfo.CurrentCulture,
                    out double maxLevel)) {

                MessageBox.Show(
                    "El nivel máximo no es válido.",
                    "Dato inválido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                TxtMaxLevel.Focus();
                return;
            }

            if (minLevel > maxLevel) {

                MessageBox.Show(
                    "El nivel mínimo no puede ser mayor que el nivel máximo.",
                    "Rango inválido",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            var request = new RouteConditionCreationRequest {
                RouteId = _route.Id,
                StationId = StationSelector.SelectedStation.Id,
                MinLevel = minLevel,
                MaxLevel = maxLevel
            };


            await _routeService
                .AddCondition(request)
                .Ok(result => {
                    CreatedCondition = result;

                    DialogResult = true;
                    Close();

                })
                .RunAsync();
        }


        private void CancelButton_Click(
            object sender,
            RoutedEventArgs e) {

            DialogResult = false;
            Close();
        }
    }
}
