using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Globalization;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Controls {

    public partial class DockCreateForm : UserControl {
        private PointLatLng _position { get; set; }
        private readonly DockService _dockService;

        public event EventHandler<Models.Classic.Dock> OnSaveSuccess;
        public event EventHandler OnCancel;

        public DockCreateForm() {
            InitializeComponent();
        }

        public DockCreateForm(PointLatLng position, DockService dockService) : this() {
            _position = position;
            _dockService = dockService;
            Loaded += DockEditForm_Loaded;
        }

        private async void DockEditForm_Loaded(object sender, RoutedEventArgs e) {
            TxtName.Focus();
            if (!_position.IsEmpty) {
                positionControl.Coordinate = _position;
            }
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
                .Create(payload)
                .Debug()
                .Ok(x => {
                    if(x == null) {
                        Debug.WriteLine("MUELLE NUEVO ES NULL!");
                    }
                    Debug.WriteLine($"MUELLE: {x.Name}");
                    OnSaveSuccess?.Invoke(this, x);
                })
                .Error(err => {
                    ShowError($"{err.Message}");
                })
                .RunAsync();


            /*
            var created = await _dockService.__deprecated_Create(payload);
            if(created != null) {
                OnSaveSuccess?.Invoke(this, created);
            } else ShowError("No se pudo crear el muelle. ");
            SetLoadingState(false); //*/
        }
        private async void __deprecated_BtnSave_Click(object sender, RoutedEventArgs e) {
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

            var payload = new {
                name = TxtName.Text.Trim(),
                latitude = pos.Lat.ToString(CultureInfo.InvariantCulture),
                longitude = pos.Lng.ToString(CultureInfo.InvariantCulture)
            };

            try {
                using var client = new HttpClient();
                var json = JsonSerializer.Serialize(payload);
                var content = new StringContent(json, Encoding.UTF8, "application/json");

                HttpResponseMessage response = await client.PostAsync($"/docks/", content);


                if (response.IsSuccessStatusCode) {
                    // OnSaveSuccess?.Invoke(this, EventArgs.Empty);
                } else {
                    ShowError($"Error en el servidor ({response.StatusCode}). Verifique los datos.");
                }
            } catch (Exception ex) {
                ShowError($"Error de conexión: {ex.Message}");
            } finally {
                SetLoadingState(false);
            }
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
