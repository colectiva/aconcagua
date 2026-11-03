using Aconcagua.Views.Shared.Map.Impl;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Documents;
using System.Windows.Input;

namespace Aconcagua.Views.Shared.Map.Panels {
    public partial class NodePropertiesPanel : UserControl {
        private readonly PointLocalManagerImpl pointLocalManager = Aconcagua.App.ServiceProvider.GetRequiredService<PointLocalManagerImpl>();
        private readonly TransportNetworkFileManager transportNetworkFileManager = Aconcagua.App.ServiceProvider.GetRequiredService<TransportNetworkFileManager>();
        private readonly ViaLocalController viaLocalController = Aconcagua.App.ServiceProvider.GetRequiredService<ViaLocalController>();

        public NodePropertiesPanel() {
            InitializeComponent();
        }

        public async void Load(ManageablePoint? point) {
            if (point == null) {
                NodePropertyGrid.SelectedObject = null;
                OutgoingHeader.Text = "Aristas salientes (0)";
                OutgoingEdgesGrid.ItemsSource = Array.Empty<NodeEdgeItem>();
                return;
            }

            var data = point.Data;
            NodePropertyGrid.SelectedObject = new NodePropertyGridItem {
                Id = data.Id.ToString(CultureInfo.InvariantCulture),
                Origin = GetOrigin(),
                Location = $"{FormatCoordinate(data.Latitude, true)}, {FormatCoordinate(data.Longitude, false)}"
            };

            var edges = new List<NodeEdgeItem>();
            edges.AddRange(point.Navigables.Select(edge => new NodeEdgeItem {
                Type = "Navegable",
                Id = edge.Data.Id,
                Sequence = null,
                OriginId = data.Id,
                TargetId = edge.Data.TargetNode.Id,
                Distance = FormatDistance(edge.Data.Distance),
                ViaId = ParseViaId(edge.Data.Via), ViaName = "N/A",
                Route = "N/A"
            }));
            edges.AddRange(point.Walkables.Select(edge => new NodeEdgeItem {
                Type = "Peatonal",
                Id = edge.Data.Id,
                Sequence = null,
                OriginId = data.Id,
                TargetId = edge.Data.Target.Id,
                Distance = FormatDistance(edge.Data.Distance),
                ViaId = ParseViaId(edge.Data.Via), ViaName = "N/A",
                Route = "N/A"
            }));
            edges.AddRange(point.Serviceables.Select(edge => new NodeEdgeItem {
                Type = "Servicio",
                Id = edge.Data.Id,
                Sequence = edge.Data.Sequence,
                OriginId = data.Id,
                TargetId = edge.Data.TargetNode.Id,
                Distance = FormatDistance(edge.Data.Distance),
                ViaId = ParseViaId(edge.Data.Via), ViaName = "N/A",
                Route = DisplayOrNotApplicable(edge.Data.Route)
            }));

            OutgoingHeader.Text = $"Aristas salientes ({edges.Count})";
            OutgoingEdgesGrid.ItemsSource = edges;
            OutgoingEdgesGrid.SelectedIndex = edges.Count > 0 ? 0 : -1;
            foreach (var edge in edges.Where(edge => edge.ViaId.HasValue)) {
                var via = await viaLocalController.GetById(edge.ViaId!.Value);
                if (via != null) edge.ViaName = via.Name;
            }
            OutgoingEdgesGrid.Items.Refresh();
        }

        private string GetOrigin() {
            if (string.IsNullOrWhiteSpace(transportNetworkFileManager.OpenedFilePath)) {
                return "Servidor";
            }

            return "Local";
        }

        private static string DisplayOrNotApplicable(string? value) {
            return string.IsNullOrWhiteSpace(value) ? "N/A" : value;
        }

        private static int? ParseViaId(string? value) {
            return int.TryParse(value, out var id) && id > 0 ? id : null;
        }

        private static string FormatDistance(double distance) {
            return $"{distance.ToString("0.##", CultureInfo.InvariantCulture)} m";
        }

        private static string FormatCoordinate(double coordinate, bool latitude) {
            var absolute = Math.Abs(coordinate);
            var degrees = Math.Floor(absolute);
            var minutesValue = (absolute - degrees) * 60;
            var minutes = Math.Floor(minutesValue);
            var seconds = (minutesValue - minutes) * 60;
            var hemisphere = latitude
                ? coordinate >= 0 ? "N" : "S"
                : coordinate >= 0 ? "E" : "O";

            return $"{degrees:0}º {minutes:00}′ {seconds:00.##}″ {hemisphere}";
        }

        private void TargetNodeLink_Click(object sender, RoutedEventArgs e) {
            if (sender is Hyperlink link && link.Tag is NodeEdgeItem edge) {
                var target = pointLocalManager.FindPointInMemory(edge.TargetId);
                if (target != null) {
                    pointLocalManager.Selected = target;
                }
            }
            e.Handled = true;
        }
        private async void ViaLink_Click(object sender, RoutedEventArgs e) {
            if (sender is Hyperlink link && link.Tag is NodeEdgeItem edge && edge.ViaId.HasValue) await viaLocalController.Load(edge.ViaId.Value);
            e.Handled = true;
        }

        private async void OutgoingEdgesGrid_PreviewKeyDown(object sender, KeyEventArgs e) {
            if (e.Key != Key.Delete || OutgoingEdgesGrid.SelectedItem is not NodeEdgeItem edge) return;
            e.Handled = true;
            var result = MessageBox.Show($"¿Está seguro que desea eliminar la arista #{edge.Id} hacia el nodo #{edge.TargetId}?\n\nEsta acción no se puede deshacer.", "Confirmar eliminación", MessageBoxButton.YesNo, MessageBoxImage.Warning, MessageBoxResult.No);
            if (result != MessageBoxResult.Yes) return;
            await pointLocalManager.DeleteEdge(edge.OriginId, edge.Id, edge.Type);
            Load(pointLocalManager.Selected);
        }

    }

    public sealed class NodePropertyGridItem {
        [Category("Nodo"), DisplayName("Id")]
        public string Id { get; init; } = string.Empty;
        [Category("Nodo"), DisplayName("Origen")]
        public string Origin { get; init; } = string.Empty;
        [Category("Nodo"), DisplayName("Ubicación")]
        public string Location { get; init; } = string.Empty;
    }

    public sealed class NodeEdgeItem {
        public string Type { get; init; } = string.Empty;
        public long Id { get; init; }
        public int? Sequence { get; init; }
        public long OriginId { get; init; }
        public long TargetId { get; init; }
        public string Distance { get; init; } = string.Empty;
        public int? ViaId { get; init; }
        public string ViaName { get; set; } = "N/A";
        public bool HasVia => ViaId.HasValue;
        public string Route { get; init; } = string.Empty;
    }
}
