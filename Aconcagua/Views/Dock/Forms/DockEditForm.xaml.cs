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

        private bool _cbe = false;
        public bool CheckboxEnabled { 
            get { return _cbe; } 
            set {
                _cbe = value;
                cbVia.IsEnabled = value;
                cbVia.Visibility = value ? Visibility.Visible : Visibility.Collapsed;
                var via = _viaLocalController.Current;
                if (value && via != null) {
                    cbVia.Content = $"Actualizar con vía {via.Name}";
                }
            }
        }

        public bool ChangeVia { get {
                return cbVia.IsChecked??false;
        } }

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

            this.CheckboxEnabled = _viaLocalController.Current != null && _viaLocalController.Current?.Id != _dock.Via.Id;
            _viaLocalController.StateChanged += _viaLocalController_StateChanged;
            Loaded += DockEditForm_Loaded;
        }

        private void _viaLocalController_StateChanged(object? sender, Models.Map.Via? e) {
            this.CheckboxEnabled = _viaLocalController.Current != null && _viaLocalController.Current?.Id != dock.Via.Id;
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

            if (!positionControl.Coordinate.HasValue) {
                ShowError("Debe seleccionar una ubicación válida en el mapa.");
                return;
            }
            var viaId = (dock.Via.Id);
            if(this.ChangeVia){
                if (_viaLocalController.Current == null) {
                    ShowError("Debe seleccionar una vía. ");
                    return;
                } else {
                    viaId = (_viaLocalController.Current.Id);
                }
            }


            await tq.RunTaskAsync("Actualizando datos del muelle", async (p, t) => {
                SetLoadingState(true);
                HideError();
                var pos = positionControl.Coordinate.Value;
                var payload = new DockUpdateRequest() {
                    Name = TxtName.Text.Trim(),
                    Latitude = pos.Lat.ToString(CultureInfo.InvariantCulture),
                    Longitude = pos.Lng.ToString(CultureInfo.InvariantCulture),
                    ViaId = viaId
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
