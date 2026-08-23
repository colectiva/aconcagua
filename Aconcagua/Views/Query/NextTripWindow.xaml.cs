using Aconcagua.Helpers;
using Aconcagua.Models.Queries;
using Aconcagua.Services;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Query {
    public partial class NextTripWindow : Window, LoggableWindow {
        private readonly Models.Dock _origin;
        private readonly Models.Dock _destination;
        private readonly QueryService _queryService;
        private readonly StatusLogger _logger;

        TextBlock LoggableWindow.LogText => this.LogText;

        public NextTripWindow(Models.Dock origin, Models.Dock destination, QueryService queryService) {
            InitializeComponent();
            _origin = origin;
            _destination = destination;
            _queryService = queryService;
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

            await _queryService
                .SpringFindNextTrip(request)
                .Ok(x => {
                    LstTrips.ItemsSource = x;
                    _logger.Log($"Se encontraron {x.Count} resultados.");
                })
                .RunAsync();

        }

        private void BtnSearch_Click(object sender, RoutedEventArgs e) {
            EjecutarBusqueda();
        }
    }
}
