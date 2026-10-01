using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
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
using System.Windows.Shapes;

namespace Aconcagua.Views.Itinerary.Windows {
    /// <summary>
    /// Interaction logic for CopyStopoversWindow.xaml
    /// </summary>
    public partial class CopyStopoversWindow : Window {
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly ItineraryService itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;
        public Models.Classic.Itinerary SourceItinerary { get; }

        public Models.Classic.Itinerary? TargetItinerary =>
            TargetItinerarySelector.SelectedItinerary;

        public TimeSpan ReferenceDistance =>
            referenceDistanceTxt.Value ?? TimeSpan.Zero;

        public Direction Direction =>
            (Direction)(CmbDirection.SelectedValue ?? Direction.FROM);

        public StopoverCopyAction Action =>
            (StopoverCopyAction)(CmbAction.SelectedValue
                ?? StopoverCopyAction.ADD);

        public TimeSpan DistanceOffset =>
            distanceOffsetTxt.Value ?? TimeSpan.Zero;

        public CopyStopoversWindow(Models.Classic.Itinerary sourceItinerary) {

            InitializeComponent();

            SourceItinerary = sourceItinerary;


            OriginItineraryText.Text =
                $"Origen: [{sourceItinerary.Id}] {sourceItinerary.Name}";

            cancelBtn.Click += CancelBtn_Click;
            confirmBtn.Click += ConfirmBtn_Click;
        }


        private void CancelBtn_Click(
            object sender,
            RoutedEventArgs e) {

            DialogResult = false;
        }


        private void ConfirmBtn_Click(
            object sender,
            RoutedEventArgs e) {

            Copy();
        }


        private async Task Copy() {

            Models.Classic.Itinerary? targetItinerary = TargetItinerary;


            if (targetItinerary == null) {
                MessageBox.Show(
                    "Seleccioná un itinerario destino.",
                    "Copiar paradas",
                    MessageBoxButton.OK,
                    MessageBoxImage.Warning);

                return;
            }

            int referenceDistance =
                (int)ReferenceDistance.TotalSeconds;

            int distanceOffset =
                (int)DistanceOffset.TotalSeconds;

            if (Action == StopoverCopyAction.SUBSTRACT)
                distanceOffset = -Math.Abs(distanceOffset);
            else
                distanceOffset = Math.Abs(distanceOffset);

            var request = new StopoverCopyRequest() {
                Source = SourceItinerary.Id,
                Target = TargetItinerary!.Id,
                ReferenceDistance = referenceDistance,
                Offset = distanceOffset,
                Direction = Direction
            };

            await tq.RunTaskAsync("Copiando paradas", async (p, t) => {
                await itineraryService
                    .CopyStopovers(request)
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(res => {
                        MessageBox.Show($"Se copiaron {res.RowsAffected} paradas. ", "Éxito");
                        p.Report(100);
                    })
                    .RunAsync();
            });
        }
    }
}
