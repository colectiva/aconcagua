using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Aconcagua.Views.Route.Panels {
    /// <summary>
    /// Interaction logic for RouteConditionPanel.xaml
    /// </summary>
    public partial class RouteConditionPanel : UserControl {
        private readonly RouteService _routeService;

        private readonly TaskQueueService _tqs =
            Aconcagua.App.ServiceProvider
                .GetRequiredService<TaskQueueService>();

        private readonly ObservableCollection<RouteCondition> _conditions =
            new();

        private readonly int _routeId;

        public RouteConditionPanel(int routeId) {
            InitializeComponent();

            _routeId = routeId;

            _routeService =
                Aconcagua.App.ServiceProvider
                    .GetRequiredService<RouteService>();

            LstConditions.ItemsSource = _conditions;

            Loaded += RouteConditionPanel_Loaded;
        }

        private async void RouteConditionPanel_Loaded(
            object sender,
            RoutedEventArgs e) {
            Loaded -= RouteConditionPanel_Loaded;

            await LoadConditions();
        }

        private async Task LoadConditions() {
            await _tqs.RunTaskAsync(
                $"Cargando condiciones de ruta #{_routeId}",
                async (progress, token) => {
                    await _routeService
                        .GetConditions(_routeId)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(conditions => {
                            Dispatcher.Invoke(() => {
                                _conditions.Clear();

                                foreach (var condition in conditions) {
                                    _conditions.Add(condition);
                                }
                            });
                        })
                        .RunAsync();
                });
        }

        private async void MIDelete_Click(
            object sender,
            RoutedEventArgs e) {
            if (sender is not MenuItem menuItem)
                return;

            if (menuItem.Parent is not ContextMenu contextMenu)
                return;

            if (contextMenu.PlacementTarget is not FrameworkElement element)
                return;

            if (element.DataContext is not RouteCondition condition)
                return;

            await DeleteCondition(condition);
        }

        private async Task DeleteCondition(RouteCondition condition) {
            var result = MessageBox.Show(
                $"¿Eliminar esta condición de la ruta?",
                "Confirmar eliminación",
                MessageBoxButton.YesNo,
                MessageBoxImage.Warning);

            if (result != MessageBoxResult.Yes)
                return;

            await _tqs.RunTaskAsync(
                $"Eliminando condición #{condition.Id}",
                async (progress, token) => {
                    await _routeService
                        .DeleteCondition(condition.Id)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(_ => {
                            Dispatcher.Invoke(() => {
                                _conditions.Remove(condition);
                            });
                        })
                        .RunAsync();
                });
        }
    }
}
