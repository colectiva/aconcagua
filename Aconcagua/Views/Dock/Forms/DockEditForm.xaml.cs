using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Controls {
    public partial class DockEditForm : UserControl {
        private readonly Models.Classic.Dock dock;
        private readonly AuthService _authService;
        private readonly DockService _dockService;
        private readonly ViaLocalController _viaLocalController;
        private readonly MarkerDesignRepository _markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        // Eventos para notificar a la ventana o vista contenedora
        public event EventHandler<Models.Classic.Dock> OnSaveSuccess;
        public event EventHandler OnCancel;

       


        public DockEditForm() {
            InitializeComponent();
        }

        public DockEditForm(Models.Classic.Dock _dock) : this() {
            dock = _dock;
            _authService = Aconcagua.App.ServiceProvider.GetService<AuthService>()!;
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            _viaLocalController = Aconcagua.App.ServiceProvider.GetService<ViaLocalController>()!;
            TxtName.Text = dock.Name;
            
            positionControl.Coordinate = dock.Position;
            viaSelector.SelectedVia = dock.Via;
            CmbType.SelectedValue = dock.Type;
            Loaded += DockEditForm_Loaded;
        }


        private async void DockEditForm_Loaded(object sender, RoutedEventArgs e) {
        }

        public string BuildViaURI(int id) {
            return $"{_authService.BaseUrl}/api/vias/{id}";
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e) {

            if (string.IsNullOrWhiteSpace(TxtName.Text)) {
                ShowError("El nombre es requerido.");
                return;
            }

            if(!(CmbType.SelectedValue is DockType selectedType)) {
                ShowError("Debe seleccionar un tipo válido.");
                return;
            }

            if (!positionControl.Coordinate.HasValue) {
                ShowError("Debe seleccionar una ubicación válida en el mapa.");
                return;
            }
            if(viaSelector.SelectedVia == null) {
                ShowError("Debe seleccionar una vía válida.");
                return;
            }


            await tq.RunTaskAsync("Actualizando datos del muelle", async (p, t) => {
                SetLoadingState(true);
                HideError();
                var pos = positionControl.Coordinate.Value;
                var payload = new DockUpdateRequest() {
                    Name = TxtName.Text.Trim(),
                    Latitude = pos.Lat.ToString(CultureInfo.InvariantCulture),
                    Longitude = pos.Lng.ToString(CultureInfo.InvariantCulture),
                    Type = CmbType.SelectedValue is DockType selectedType ? selectedType : dock.Type,
                    ViaId = viaSelector.SelectedVia!.Id
                };
                await _dockService
                    .Update(dock.Id, payload)
                    .Debug().WithCancellation(t).ReportProgress(p)
                    .Ok(x => {
                        _markerDesignRepository.AddOrUpdate(x);
                        OnSaveSuccess?.Invoke(this, x);
                    })
                    .Error(e => ShowError(e.Message))
                    .RunAsync();
                SetLoadingState(false);
            });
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
