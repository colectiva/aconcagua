using Aconcagua.Core.App;
using Aconcagua.Core.Network;
using Aconcagua.Models.Api.Queries;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using GMap.NET;
using Microsoft.Extensions.DependencyInjection;
using System.Net;
using System.Globalization;
using System.Windows.Media;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Aconcagua.Views.Query {

    public class RouteStatusConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value switch {
                RouteStatus.OK => "Programado",
                RouteStatus.UNKNOWN => "Programado",
                RouteStatus.LOW_TIDE => "Sujeto a marea baja",
                RouteStatus.HIGH_TIDE => "Sujeto a marea alta",
                _ => ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }
    public class OperationStatusConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value switch {
                OperationStatus.CONFIRMED => "Confirmado",
                OperationStatus.DELAYED => "Con demoras",
                OperationStatus.CANCELLED => "Cancelado",
                _ => ""
            };
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }

    public class NullToVisibilityConverter : IValueConverter {
        public object Convert(object value, Type targetType, object parameter, CultureInfo culture) {
            return value == null
                ? Visibility.Collapsed
                : Visibility.Visible;
        }

        public object ConvertBack(object value, Type targetType, object parameter, CultureInfo culture)
            => throw new NotImplementedException();
    }


    public partial class NextTripWindow : Window, LoggableWindow {
        private readonly record struct LegColor(string Name, Color Color);

        private sealed class TripLegViewModel {
            public Leg Leg { get; }
            public string ColorName { get; }
            public SolidColorBrush ColorBrush { get; }
            public string RouteName { get; }

            public TripLegViewModel(Leg leg, string colorName, Color color) {
                Leg = leg;
                ColorName = colorName;
                ColorBrush = new SolidColorBrush(color);
                RouteName = leg.Route?.Name ?? $"Recorrido #{leg.Route?.Id}";
            }
        }

        private sealed class TripViewModel {
            public Trip Trip { get; }
            public List<TripLegViewModel> Legs { get; }

            public TimeOnly DepartureTime => Trip.DepartureTime;
            public TimeOnly ArrivalTime => Trip.ArrivalTime;
            public int Duration => Trip.Duration;
            public int Transfers => Trip.Transfers;
            public bool ConnectionUncertain => Trip.ConnectionUncertain;
            public string StartDockName => Legs.FirstOrDefault()?.Leg.Start?.Dock?.Name ?? "-";
            public string EndDockName => Legs.LastOrDefault()?.Leg.End?.Dock?.Name ?? "-";

            public TripViewModel(Trip trip, List<TripLegViewModel> legs) {
                Trip = trip;
                Legs = legs;
            }
        }

        private readonly Models.Classic.Dock _origin;
        private readonly Models.Classic.Dock _destination;
        private readonly QueryService _queryService;
        private readonly MapOverlayService _overlayService;
        private readonly StatusLogger _logger;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private int _routeRequestVersion;

        private const string NextTripRouteGroup = "next_trip_route";
        private static readonly LegColor[] LegColors = [
            new("Rojo", Color.FromRgb(229, 57, 53)),
            new("Azul", Color.FromRgb(30, 136, 229)),
            new("Verde", Color.FromRgb(67, 160, 71)),
            new("Naranja", Color.FromRgb(251, 140, 0)),
            new("Violeta", Color.FromRgb(142, 36, 170))
        ];
        private static readonly Color TransferDockColor = Color.FromRgb(255, 193, 7);

        TextBlock LoggableWindow.LogText => this.LogText;

        public NextTripWindow(
            Models.Classic.Dock origin,
            Models.Classic.Dock destination) {

            InitializeComponent();

            _origin = origin;
            _destination = destination;

            _queryService =
                Aconcagua.App.ServiceProvider.GetService<QueryService>()!;
            _overlayService =
                Aconcagua.App.ServiceProvider.GetService<MapOverlayService>()!;

            _logger = new StatusLogger(this);

            TxtRouteInfo.Text = $"{_origin.Name} → {_destination.Name}";

            DpDate.SelectedDate = DateTime.Today;
            TpTime.Value = DateTime.Now;

            EjecutarBusqueda();
        }

        private async void EjecutarBusqueda() {

            if (TpTime.Value == null || DpDate.SelectedDate == null)
                return;

            _logger.Log("Buscando viajes con combinaciones...");

            DateTime date = DpDate.SelectedDate.Value;

            var query = new TripQuery {
                Origin = _origin.Id,
                Destination = _destination.Id,
                Time = TimeOnly.FromDateTime(TpTime.Value.Value),
                Date = DateOnly.FromDateTime(date),
                Limit = 20
            };

            await tq.RunTaskAsync(
                "Calculando viajes",
                async (p, t) => {

                    await _queryService
                        .FindCombinedTrips(query)
                        .Ok(trips => {
                            var items = trips.Select(CreateTripViewModel).ToList();
                            LstTrips.ItemsSource = items;
                            _logger.Log(
                                $"Se encontraron {items.Count} resultados.");
                        })
                        .RunAsync();
                });
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e) {
            EjecutarBusqueda();
        }

        private async void LstTrips_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (LstTrips.SelectedItem is not TripViewModel selectedTrip)
                return;

            int requestVersion = ++_routeRequestVersion;
            _overlayService.ClearGroup(NextTripRouteGroup);

            if (selectedTrip.Legs.Count == 0)
                return;

            await tq.RunTaskAsync(
                "Dibujando recorridos",
                async (progress, token) => {
                    foreach (var legItem in selectedTrip.Legs) {
                        if (requestVersion != _routeRequestVersion)
                            return;

                        var leg = legItem.Leg;
                        if (leg.Route == null || leg.Start?.Dock == null || leg.End?.Dock == null)
                            continue;

                        var request = new DockRouteRequest {
                            OriginDockId = leg.Start.Dock.Id,
                            DestinationDockId = leg.End.Dock.Id
                        };

                        await _queryService
                            .FindDockRoute(leg.Route.Id, request)
                            .WithCancellation(token)
                            .ReportProgress(progress)
                            .Ok(route => {
                                if (requestVersion != _routeRequestVersion)
                                    return;

                                var points = route.Coordinates
                                    .OrderBy(coordinate => coordinate.Sequence)
                                    .Select(coordinate => new PointLatLng(
                                        coordinate.Latitude,
                                        coordinate.Longitude))
                                    .ToList();

                                if (points.Count >= 2) {
                                    Dispatcher.Invoke(() => {
                                        if (requestVersion == _routeRequestVersion)
                                            _overlayService.DrawRouteSegment(
                                                NextTripRouteGroup,
                                                points,
                                                legItem.ColorBrush.Color);
                                    });
                                }
                            })
                            .FatalError(error => {
                                if (requestVersion != _routeRequestVersion)
                                    return;

                                if (error.Status == HttpStatusCode.NotFound) {
                                    Dispatcher.Invoke(() => {
                                        if (requestVersion == _routeRequestVersion)
                                            _overlayService.DrawCurvedRouteFallbackSegment(
                                                NextTripRouteGroup,
                                                leg.Start.Dock.Position,
                                                leg.End.Dock.Position,
                                                legItem.ColorBrush.Color);
                                    });
                                    return;
                                }

                                Dispatcher.Invoke(() =>
                                    ErrorHandler.Detailed(HttpErrorTemplate.Default())(error));
                            })
                            .RunAsync();
                    }

                    var transferDocks = GetTransferDocks(selectedTrip.Trip);
                    Dispatcher.Invoke(() => {
                        if (requestVersion != _routeRequestVersion)
                            return;

                        foreach (var dock in transferDocks) {
                            _overlayService.DrawTransferDockMarker(
                                NextTripRouteGroup,
                                dock.Position,
                                TransferDockColor);
                        }
                    });
                });
        }

        private TripViewModel CreateTripViewModel(Trip trip) {
            var legs = trip.Legs
                .Select((leg, index) => {
                    var color = LegColors[index % LegColors.Length];
                    return new TripLegViewModel(leg, color.Name, color.Color);
                })
                .ToList();

            return new TripViewModel(trip, legs);
        }

        private List<Models.Classic.Dock> GetTransferDocks(Trip trip) {
            var docks = new Dictionary<int, Models.Classic.Dock>();

            for (int i = 0; i < trip.Legs.Count - 1; i++) {
                var currentEndDock = trip.Legs[i].End?.Dock;
                var nextStartDock = trip.Legs[i + 1].Start?.Dock;

                if (currentEndDock != null)
                    docks[currentEndDock.Id] = currentEndDock;

                if (nextStartDock != null)
                    docks[nextStartDock.Id] = nextStartDock;
            }

            return docks.Values.ToList();
        }
    }
}
