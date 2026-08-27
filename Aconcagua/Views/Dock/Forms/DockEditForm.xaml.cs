using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using GMap.NET;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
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

                HttpResponseMessage response = await client.PutAsync($"http://localhost:8000/docks/{dock.Id}", content);


                if (response.IsSuccessStatusCode) {
                    //OnSaveSuccess?.Invoke(this, EventArgs.Empty);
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
