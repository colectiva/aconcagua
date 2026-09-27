using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic.Hydrology;
using LiveChartsCore;
using LiveChartsCore.Kernel;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using Microsoft.Extensions.DependencyInjection;
using SkiaSharp;
using System.Collections.ObjectModel;
using System.Windows;
using System.Windows.Controls;
using LiveChartsCore.SkiaSharpView.Painting.Effects;

namespace Aconcagua.Views.Tide.Panels {
    /// <summary>
    /// Interaction logic for TideChartPanel.xaml
    /// </summary>
    public partial class TideChartPanel : UserControl {
        private readonly TideService tideService = Aconcagua.App.ServiceProvider.GetService<TideService>()!;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public TideChartPanel(NetworkStation station) {
            InitializeComponent();

            this.ph.Title = $"{station.Name}: Mareas";
            var ySections = new List<RectangularSection>();

            if (station.EvacuationLevel.HasValue) {
                ySections.Add(new RectangularSection {
                    Yi = station.EvacuationLevel.Value,
                    Yj = station.EvacuationLevel.Value,
                    Stroke = new SolidColorPaint(SKColors.Red) { StrokeThickness = 1, PathEffect = new DashEffect(new float[] { 6, 6 }) },
                    Label = "Evacuación"
                });
            }

            if (station.WarningLevel.HasValue) {
                ySections.Add(new RectangularSection {
                    Yi = station.WarningLevel.Value,
                    Yj = station.WarningLevel.Value,
                    Stroke = new SolidColorPaint(SKColors.Orange) { StrokeThickness = 1, PathEffect = new DashEffect(new float[] { 6, 6 }) },
                    Label = "Alerta"
                });
            }

            if (station.LowTideLevel.HasValue) {
                ySections.Add(new RectangularSection {
                    Yi = station.LowTideLevel.Value,
                    Yj = station.LowTideLevel.Value,
                    Stroke = new SolidColorPaint(SKColors.Purple) { StrokeThickness = 1, PathEffect = new DashEffect(new float[] { 6, 6 }) },
                    Label = "Bajamar"
                });
            }
            Chart.Series = new ObservableCollection<ISeries>();

            Chart.XAxes = new[]
            {
                new Axis
                {
                    Labeler = value =>
                    {
                        var date = DateTimeOffset.FromUnixTimeSeconds((long)value).ToLocalTime();
                        var now = DateTimeOffset.Now;
                        if (date >= now.AddHours(-24)) return date.ToString("HH:mm");
                        return date.ToString("dd/M HH:mm");
                    },
                    TextSize = 10
                }
            };

            Chart.YAxes = new[] {
                new Axis {
                    TextSize = 10
                }
            };

            Chart.Sections = ySections;

            tq.RunTaskAsync("Obteniendo datos medidos de marea", async (p, t) => {
                await tideService
                    .TopData(station.Id)
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(SetTides)
                    .RunAsync();
            });

            tq.RunTaskAsync("Obteniendo pronósticos de marea", async (p, t) => {
                await tideService
                    .TodayForecast(station.Id)
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(list => {
                        var forecastValues = list.OrderBy(x => x.Start).ToList();
                        var forecastSeries = new LiveChartsCore.SkiaSharpView.LineSeries<Models.Classic.Hydrology.Tide> {
                            Values = forecastValues,
                            Name = "Pronóstico",
                            GeometrySize = 1,
                            Stroke = new SolidColorPaint(SKColors.Goldenrod) { StrokeThickness = 0.5f },
                            Fill = new LinearGradientPaint(
                                new[] {
                                    SKColors.Goldenrod.WithAlpha(150),
                                    SKColors.Goldenrod.WithAlpha(0)
                                },
                                new SKPoint(0.5f, 0),
                                new SKPoint(0.5f, 1)
                            ),
                            Mapping = (tide, point) => new Coordinate(
                                new DateTimeOffset(tide.Start).ToUnixTimeSeconds(),
                                tide.Value
                            )
                        };

                        Application.Current.Dispatcher.Invoke(() => {
                            ((ObservableCollection<ISeries>)Chart.Series).Add(forecastSeries);
                        });
                    })
                    .RunAsync();
            });
        }

        public void SetTides(List<Models.Classic.Hydrology.Tide> tides) {
            var values = tides.OrderBy(t => t.Start).ToList();

            var measuredSeries = new LineSeries<Models.Classic.Hydrology.Tide> {
                Values = values,
                Name = "Medición",
                GeometrySize = 2,
                Stroke = new SolidColorPaint(SKColors.CornflowerBlue) { StrokeThickness = 1 },
                Fill = new LinearGradientPaint(
                    new[] {
                        SKColors.CornflowerBlue.WithAlpha(150), 
                        SKColors.CornflowerBlue.WithAlpha(0)  
                    },
                    new SKPoint(0.5f, 0),
                    new SKPoint(0.5f, 1)  
                ),
                Mapping = (tide, point) => new Coordinate(
                    new DateTimeOffset(tide.Start).ToUnixTimeSeconds(),
                    tide.Value
                )
            };

            Application.Current.Dispatcher.Invoke(() => {
                ((ObservableCollection<ISeries>)Chart.Series).Add(measuredSeries);
            });
        }
    }
}
