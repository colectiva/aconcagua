using Aconcagua.Core.App;
using Aconcagua.Models.Api.Queries;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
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
        private readonly Models.Classic.Dock _origin;
        private readonly Models.Classic.Dock _destination;
        private readonly QueryService _queryService;
        private readonly StatusLogger _logger;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        TextBlock LoggableWindow.LogText => this.LogText;

        public NextTripWindow(
            Models.Classic.Dock origin,
            Models.Classic.Dock destination) {

            InitializeComponent();

            _origin = origin;
            _destination = destination;

            _queryService =
                Aconcagua.App.ServiceProvider.GetService<QueryService>()!;

            _logger = new StatusLogger(this);

            TxtRouteInfo.Text = $"{_origin.Name} → {_destination.Name}";

            DpDate.SelectedDate = DateTime.Today;
            TpTime.Value = DateTime.Now;

            EjecutarBusqueda();
        }

        private char GetWeekday(DayOfWeek day) {
            return day switch {
                DayOfWeek.Monday => 'L',
                DayOfWeek.Tuesday => 'M',
                DayOfWeek.Wednesday => 'X',
                DayOfWeek.Thursday => 'J',
                DayOfWeek.Friday => 'V',
                DayOfWeek.Saturday => 'S',
                DayOfWeek.Sunday => 'D',
                _ => 'L'
            };
        }


        private async void EjecutarBusqueda() {

            if (TpTime.Value == null || DpDate.SelectedDate == null)
                return;

            _logger.Log("Buscando próximos viajes...");

            DateTime date = DpDate.SelectedDate.Value;

            var request = new NextTripRequest {
                OriginId = _origin.Id,
                DestinationId = _destination.Id,
                Time = TimeOnly.FromDateTime(TpTime.Value.Value),
                Weekday = GetWeekday(date.DayOfWeek),
                Date = DateOnly.FromDateTime(date)
            };

            await tq.RunTaskAsync(
                "Calculando viajes",
                async (p, t) => {

                    await _queryService
                        .SpringFindNextTrip(request)
                        .Ok(x => {
                            LstTrips.ItemsSource = x;
                            _logger.Log(
                                $"Se encontraron {x.Count} resultados.");
                        })
                        .RunAsync();
                });
        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e) {
            EjecutarBusqueda();
        }
    }
}
