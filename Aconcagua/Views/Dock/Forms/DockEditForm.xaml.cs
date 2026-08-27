using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Controls {
    public partial class DockEditForm : UserControl {
        private readonly Models.Classic.Dock dock;
        private readonly DockService _dockService;

        // Eventos para notificar a la ventana o vista contenedora
        public event EventHandler<Models.Classic.Dock> OnSaveSuccess;
        public event EventHandler OnCancel;

        public DockEditForm() {
            InitializeComponent();
        }

        public DockEditForm(Models.Classic.Dock _dock) : this() {
            dock = _dock;
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            TxtName.Text = dock.Name;
            positionControl.Coordinate = dock.Position;

            Loaded += DockEditForm_Loaded;
        }

        private async void DockEditForm_Loaded(object sender, RoutedEventArgs e) {
        }


        private async void BtnSave_Click(object sender, RoutedEventArgs e) {

            if (string.IsNullOrWhiteSpace(TxtName.Text)) {
                ShowError("El nombre es requerido.");
                return;
            }

            if (!positionControl.Coordinate.HasValue) {
                ShowError("Debe seleccionar una ubicación válida en el mapa.");
                return;
            }

            SetLoadingState(true);
            HideError();
            var pos = positionControl.Coordinate.Value;
            var payload = new DockCreationRequest() {
                Name = TxtName.Text.Trim(),
                Latitude = pos.Lat.ToString(CultureInfo.InvariantCulture),
                Longitude = pos.Lng.ToString(CultureInfo.InvariantCulture)
            };
            await _dockService
                .Update(dock.Id, payload)
                .Debug()
                .Ok(x => OnSaveSuccess?.Invoke(this, x))
                .Error(e => ShowError(e.Message))
                .RunAsync();
            SetLoadingState(false);
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            OnCancel?.Invoke(this, EventArgs.Empty);
        }

        private void ShowError(string message) {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }

        private void HideError() {
            TxtError.Text = string.Empty;
            TxtError.Visibility = Visibility.Collapsed;
        }

        private void SetLoadingState(bool isLoading) {
            BtnSave.IsEnabled = !isLoading;
            BtnCancel.IsEnabled = !isLoading;
            TxtName.IsEnabled = !isLoading;
            positionControl.IsEnabled = !isLoading;
        }
    }
}
