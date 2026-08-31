using Aconcagua.Core.App;
using Aconcagua.Models.Api.Queries;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Query {
    public partial class NextTripWindow : Window, LoggableWindow {
        private readonly Models.Classic.Dock _origin;
        private readonly Models.Classic.Dock _destination;
        private readonly QueryService _queryService;
        private readonly StatusLogger _logger;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        TextBlock LoggableWindow.LogText => this.LogText;

        public NextTripWindow(Models.Classic.Dock origin, Models.Classic.Dock destination) {
            InitializeComponent();
            _origin = origin;
            _destination = destination;
            _queryService = Aconcagua.App.ServiceProvider.GetService<QueryService>()!;
            _logger = new StatusLogger(this);

            TxtRouteInfo.Text = $"{_origin.Name} -> {_destination.Name}";

            TpTime.Value = DateTime.Now;
            CargarDiasSemana();

            EjecutarBusqueda();
        }

        private void CargarDiasSemana() {
            var dias = new List<KeyValuePair<string, char>> {
                new KeyValuePair<string, char>("Lunes", 'L'),
                new KeyValuePair<string, char>("Martes", 'M'),
                new KeyValuePair<string, char>("Miércoles", 'X'),
                new KeyValuePair<string, char>("Jueves", 'J'),
                new KeyValuePair<string, char>("Viernes", 'V'),
                new KeyValuePair<string, char>("Sábado", 'S'),
                new KeyValuePair<string, char>("Domingo", 'D'),
                new KeyValuePair<string, char>("Feriado", 'F')
            };
            CbWeekday.ItemsSource = dias;

            CbWeekday.SelectedIndex = GetCurrentWeekdayIndex(DateTime.Now.DayOfWeek);
        }

        private int GetCurrentWeekdayIndex(DayOfWeek day) {
            return day switch {
                DayOfWeek.Monday => 0,
                DayOfWeek.Tuesday => 1,
                DayOfWeek.Wednesday => 2,
                DayOfWeek.Thursday => 3,
                DayOfWeek.Friday => 4,
                DayOfWeek.Saturday => 5,
                DayOfWeek.Sunday => 6,
                _ => 0
            };
        }

        private async void EjecutarBusqueda() {
            if (TpTime.Value == null || CbWeekday.SelectedValue == null) return;

            _logger.Log("Buscando próximos viajes...");

            var request = new NextTripRequest {
                OriginId = _origin.Id,
                DestinationId = _destination.Id,
                Time = TimeOnly.FromDateTime(TpTime.Value.Value),
                Weekday = (char)CbWeekday.SelectedValue
            };

            await tq.RunTaskAsync("Calculando viajes", async (p, t) => {
                await _queryService
                .SpringFindNextTrip(request)
                .Ok(x => {
                    LstTrips.ItemsSource = x;
                    _logger.Log($"Se encontraron {x.Count} resultados.");
                })
                .RunAsync();
            });

        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e) {
            EjecutarBusqueda();
        }
    }
}
