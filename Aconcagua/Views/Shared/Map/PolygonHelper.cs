using Aconcagua.Models.Map;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Windows;
using System.Windows.Media;
using System.Windows.Shapes;
using Path = System.Windows.Shapes.Path;

namespace Aconcagua.Views.Shared.Map {
    public class PolygonHelper {
        private readonly GMapControl _mapControl;
        private readonly string _saveFilePath = "polygons.json";
        private List<PolygonModel> _savedPolygons = new();
        private List<GMapPolygon> _renderedPolygons = new();
        private List<GMapMarker> _previewMarkers = new();

        // Estado de dibujo
        public bool IsDrawing { get; private set; } = false;
        private List<PointLatLng> _currentDrawingPoints = new();
        private GMapPolygon? _previewPolygon;

        // Evento para el click derecho
        public event Action<PolygonModel, PointLatLng>? OnPolygonRightClicked;

        public PolygonHelper(GMapControl mapControl) {
            _mapControl = mapControl;
            // LoadFromFile();
        }

        #region Dibujo
        public void StartDrawing() {
            IsDrawing = true;
            _currentDrawingPoints.Clear();
            if (_previewPolygon != null) _mapControl.Markers.Remove(_previewPolygon);
        }

        public void AddPoint(PointLatLng point) {
            if (!IsDrawing) return;

            _currentDrawingPoints.Add(point);
            UpdatePreview();
        }

        public void FinishDrawing(string name) {
            if (!IsDrawing || _currentDrawingPoints.Count < 3) {
                CancelDrawing();
                return;
            }

            var newPolygon = new PolygonModel {
                Id = Guid.NewGuid().ToString(),
                Name = string.IsNullOrWhiteSpace(name) ? "Polígono sin nombre" : name,
                Points = new List<PointLatLng>(_currentDrawingPoints)
            };

            _savedPolygons.Add(newPolygon);
            SaveToFile();
            RenderPolygon(newPolygon);

            CancelDrawing();
        }

        public void CancelDrawing() {
            IsDrawing = false;
            _currentDrawingPoints.Clear();

            if (_previewPolygon != null) _mapControl.Markers.Remove(_previewPolygon);
            foreach (var m in _previewMarkers) _mapControl.Markers.Remove(m);
            _previewMarkers.Clear();
        }

        private void UpdatePreview() {
            if (_previewPolygon != null) _mapControl.Markers.Remove(_previewPolygon);
            foreach (var m in _previewMarkers) _mapControl.Markers.Remove(m);
            _previewMarkers.Clear();

            // 2. Dibujar un puntito por cada clic para tener feedback visual
            foreach (var p in _currentDrawingPoints) {
                var dot = new GMapMarker(p) {
                    Shape = new Ellipse { Width = 8, Height = 8, Fill = Brushes.Red, Margin = new Thickness(-4, -4, 0, 0) },
                    ZIndex = 100
                };
                _previewMarkers.Add(dot);
                _mapControl.Markers.Add(dot);
            }

            // 3. Dibujar la forma del polígono si hay 2 o más puntos
            if (_currentDrawingPoints.Count >= 2) {
                _previewPolygon = CreateWpfPolygon(_currentDrawingPoints, Brushes.LightBlue, 0.4, false);
                _mapControl.Markers.Add(_previewPolygon);
            }
        }
        #endregion

        #region Renderizado e Interacción
        private void RenderPolygon(PolygonModel model) {
            if (!model.IsVisible) return;

            var gmapPoly = CreateWpfPolygon(model.Points, Brushes.DodgerBlue, 0.4, true);

            if (gmapPoly.Shape is Path path) {
                // Asignar el clic derecho al Shape de WPF
                path.MouseRightButtonDown += (s, e) => {
                    e.Handled = true;
                    // Calcular posición del clic en el mapa para menús contextuales
                    var mousePos = e.GetPosition(_mapControl);
                    var latLng = _mapControl.FromLocalToLatLng((int)mousePos.X, (int)mousePos.Y);

                    OnPolygonRightClicked?.Invoke(model, latLng);
                };
            }

            _renderedPolygons.Add(gmapPoly);
            _mapControl.Markers.Add(gmapPoly);
        }

        private GMapPolygon CreateWpfPolygon(List<PointLatLng> points, Brush fill, double opacity, bool isHitTestVisible) {
            var path = new System.Windows.Shapes.Path {
                Stroke = Brushes.DarkBlue,
                StrokeThickness = 2,
                Fill = fill,
                Opacity = opacity,
                IsHitTestVisible = isHitTestVisible // Fundamental para detectar clics
            };

            return new GMapPolygon(points) { Shape = path };
        }

        public void ClearRendered() {
            foreach (var poly in _renderedPolygons) {
                _mapControl.Markers.Remove(poly);
            }
            _renderedPolygons.Clear();
        }

        public void RefreshMap() {
            ClearRendered();
            foreach (var model in _savedPolygons) {
                RenderPolygon(model);
            }
        }
        #endregion

        #region Gestión de datos (JSON)
        public void SaveToFile() {
            var json = JsonSerializer.Serialize(_savedPolygons, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_saveFilePath, json);
        }

        public void LoadFromFile() {
            if (!File.Exists(_saveFilePath)) return;
            var json = File.ReadAllText(_saveFilePath);
            var data = JsonSerializer.Deserialize<List<PolygonModel>>(json);
            if (data != null) {
                _savedPolygons = data;
                RefreshMap();
            }
        }

        public void DeletePolygon(string id) {
            var poly = _savedPolygons.FirstOrDefault(p => p.Id == id);
            if (poly != null) {
                _savedPolygons.Remove(poly);
                SaveToFile();
                RefreshMap();
            }
        }

        public void ToggleVisibility(string id, bool isVisible) {
            var poly = _savedPolygons.FirstOrDefault(p => p.Id == id);
            if (poly != null) {
                poly.IsVisible = isVisible;
                SaveToFile();
                RefreshMap();
            }
        }
        #endregion
    }
}