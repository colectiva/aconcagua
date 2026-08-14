using Aconcagua.Services;
using GMap.NET;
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
        private readonly int? _dockId;
        private readonly IDockService _dockService;

        // Eventos para notificar a la ventana o vista contenedora
        public event EventHandler OnSaveSuccess;
        public event EventHandler OnCancel;

        public DockEditForm() {
            InitializeComponent();
        }

        // Constructor inyectando el ID y el servicio
        public DockEditForm(int dockId, IDockService dockService) : this() {
            _dockId = dockId;
            _dockService = dockService;

            Loaded += DockEditForm_Loaded;
        }

        private async void DockEditForm_Loaded(object sender, RoutedEventArgs e) {
            if (_dockId.HasValue) {
                await LoadDockDataAsync(_dockId.Value);
            }
        }

        private async Task LoadDockDataAsync(int id) {
            SetLoadingState(true);
            HideError();

            try {
                // Si tu DockService tiene un GetDockByIdAsync podrías usarlo acá.
                // En su defecto, buscamos en la lista desplegada:
                var docks = await _dockService.GetDocksAsync();
                var dock = docks.Find(d => d.Id == id);

                if (dock != null) {
                    TxtName.Text = dock.Name;
                    TxtName.Focus();
                    positionControl.Coordinate = dock.Position;
                } else {
                    ShowError("No se encontró el muelle solicitado.");
                }
            } catch (Exception ex) {
                ShowError($"Error al cargar el muelle: {ex.Message}");
            } finally {
                SetLoadingState(false);
            }
        }

        private async void BtnSave_Click(object sender, RoutedEventArgs e) {
            if(!_dockId.HasValue) {
                ShowError("ID de muelle no válido.");
                return;
            }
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

                HttpResponseMessage response = await client.PutAsync($"http://localhost:8000/docks/{_dockId.Value}", content);
                

                if (response.IsSuccessStatusCode) {
                    OnSaveSuccess?.Invoke(this, EventArgs.Empty);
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
