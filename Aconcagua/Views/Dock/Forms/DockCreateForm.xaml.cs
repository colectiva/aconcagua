using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Shared.Map;
using GMap.NET;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Globalization;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Controls {

    public partial class DockCreateForm : UserControl {
        private PointLatLng _position { get; set; }
        private readonly AuthService _authService;
        private readonly DockService _dockService;
        private readonly MarkerDesignRepository _markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
        private readonly ViaLocalController _viaLocalController;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public event EventHandler<Models.Classic.Dock> OnSaveSuccess;
        public event EventHandler OnCancel;

        public DockCreateForm() {
            InitializeComponent();
        }

        public DockCreateForm(PointLatLng position) : this() {
            _position = position;
            _authService = Aconcagua.App.ServiceProvider.GetService<AuthService>()!;
            _dockService = Aconcagua.App.ServiceProvider.GetService<DockService>()!;
            _viaLocalController = Aconcagua.App.ServiceProvider.GetService<ViaLocalController>()!;

            _viaLocalController.StateChanged += _viaLocalController_StateChanged;
            TxtVia.Text = $"Via: {_viaLocalController.Current?.Name ?? "N/A"}";
            Loaded += DockEditForm_Loaded;
        }

        private void _viaLocalController_StateChanged(object? sender, Models.Map.Via? e) {
            TxtVia.Text = $"Via: {e?.Name?? "N/A"}";
        }

        private async void DockEditForm_Loaded(object sender, RoutedEventArgs e) {
            TxtName.Focus();
            if (!_position.IsEmpty) {
                positionControl.Coordinate = _position;
            }
        }

        public string BuildViaURI() {
            return $"{_authService.BaseUrl}/api/vias/{_viaLocalController.Current.Id}";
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

            if (_viaLocalController.Current == null) {
                ShowError("Debe seleccionar una vía. ");
                return;
            }


            await tq.RunTaskAsync("Creando muelle", async (p, t) => {
                SetLoadingState(true);
                HideError();

                var pos = positionControl.Coordinate.Value;

                var payload = new DockCreationRequest() {
                    Name = TxtName.Text.Trim(),
                    Latitude = pos.Lat.ToString(CultureInfo.InvariantCulture),
                    Longitude = pos.Lng.ToString(CultureInfo.InvariantCulture),
                    Via = BuildViaURI()
                };

                await _dockService
                    .Create(payload)
                    .Debug()
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(x => {
                        if (x == null) {
                            Debug.WriteLine("MUELLE NUEVO ES NULL!");
                        }
                        _markerDesignRepository.AddOrUpdate(x);
                        OnSaveSuccess?.Invoke(this, x);
                    })
                    .Error(err => {
                        ShowError($"{err.Message}");
                    })
                    .RunAsync();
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
