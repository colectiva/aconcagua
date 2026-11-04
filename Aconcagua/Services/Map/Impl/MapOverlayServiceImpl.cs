using Aconcagua.Models;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.RegularExpressions;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Media.Effects;
using System.Windows.Shapes;

namespace Aconcagua.Services.Map.Impl {

    public class MapOverlayServiceImpl : MapOverlayService {

        private readonly MapService _mapService;
        private readonly Dictionary<string, List<GMapMarker>> _overlayGroups = new();
        public event EventHandler? OnGroupsChanged;
        public MapOverlayServiceImpl() {
            this._mapService = App.ServiceProvider.GetService<MapService>()!;
        }

        public IEnumerable<string> ActiveGroups => _overlayGroups.Keys;

        private const double NextTripRouteThickness = 9;


        /// <summary>
        /// Dibuja el origen, la línea punteada y el cartel de distancia asociándolo a un groupId.
        /// </summary>
        public void DrawRouteWithDistance(string groupId, PointLatLng origin, PointLatLng destination, string distanceText) {
            bool isNewGroup = !_overlayGroups.ContainsKey(groupId);
            EnsureGroupExists(groupId);

            // 1. Dibujar punto de origen (Círculo rojo)
            var originShape = new Ellipse {
                Width = 12,
                Height = 12,
                Fill = Brushes.Red,
                Stroke = Brushes.White,
                StrokeThickness = 2
            };
            var originMarker = new GMapMarker(origin) {
                Shape = originShape,
                Offset = new Point(-6, -6),
                ZIndex = 100
            };
            AddMarkerToGroup(groupId, originMarker);

            // 2. Dibujar línea punteada
            var routePoints = new List<PointLatLng> { origin, destination };
            var route = new GMapRoute(routePoints) {
                Shape = new Path {
                    Stroke = SystemColors.HighlightBrush,
                    StrokeThickness = 2,
                    StrokeDashArray = new DoubleCollection { 4, 2 },
                    Opacity = 0.8
                }
            };
            AddMarkerToGroup(groupId, route);

            // 3. Dibujar cartel de distancia en el punto medio
            double midLat = (origin.Lat + destination.Lat) / 2.0;
            double midLng = (origin.Lng + destination.Lng) / 2.0;

            var labelMarker = new GMapMarker(new PointLatLng(midLat, midLng)) {
                Shape = CreateDistanceBadge(distanceText),
                Offset = new Point(-20, -10),
                ZIndex = 50
            };
            AddMarkerToGroup(groupId, labelMarker);
            if (isNewGroup) {
                OnGroupsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        public void DrawRoute(string groupId, IReadOnlyList<PointLatLng> points) {
            if (points == null || points.Count < 2)
                return;

            ClearGroup(groupId);
            EnsureGroupExists(groupId);

            var route = new GMapRoute(points.ToList()) {
                Shape = new Path {
                    Stroke = SystemColors.HighlightBrush,
                    StrokeThickness = NextTripRouteThickness,
                    IsHitTestVisible = false
                },
                ZIndex = 35
            };

            AddMarkerToGroup(groupId, route);
        }

        public void DrawCurvedRouteFallback(string groupId, PointLatLng origin, PointLatLng destination) {
            ClearGroup(groupId);
            EnsureGroupExists(groupId);

            double deltaLat = destination.Lat - origin.Lat;
            double deltaLng = destination.Lng - origin.Lng;
            double length = Math.Sqrt(deltaLat * deltaLat + deltaLng * deltaLng);

            if (length == 0) {
                DrawRoute(groupId, new[] { origin, destination });
                return;
            }

            double normalLat = -deltaLng / length;
            double normalLng = deltaLat / length;
            double curve = length * 0.12;
            var control = new PointLatLng(
                (origin.Lat + destination.Lat) / 2 + normalLat * curve,
                (origin.Lng + destination.Lng) / 2 + normalLng * curve);
            var points = new List<PointLatLng>();

            for (int i = 0; i <= 16; i++) {
                double t = i / 16d;
                double inverse = 1 - t;
                points.Add(new PointLatLng(
                    inverse * inverse * origin.Lat + 2 * inverse * t * control.Lat + t * t * destination.Lat,
                    inverse * inverse * origin.Lng + 2 * inverse * t * control.Lng + t * t * destination.Lng));
            }

            var route = new GMapRoute(points) {
                Shape = new Path {
                    Stroke = SystemColors.HighlightBrush,
                    StrokeThickness = NextTripRouteThickness,
                    StrokeDashArray = new DoubleCollection { 8, 5 },
                    IsHitTestVisible = false
                },
                ZIndex = 35
            };

            AddMarkerToGroup(groupId, route);
        }

        /// <summary>
        /// Elimina únicamente los marcadores/rutas pertenecientes a un grupo específico.
        /// </summary>
        public void ClearGroup(string groupId) {
            if (_overlayGroups.TryGetValue(groupId, out var markers)) {
                foreach (var marker in markers) {
                    _mapService.Map.Markers.Remove(marker);
                }
                markers.Clear();
                _overlayGroups.Remove(groupId);

                // Notificamos que se eliminó un grupo
                OnGroupsChanged?.Invoke(this, EventArgs.Empty);
            }
        }

        /// <summary>
        /// Elimina todas las capas temporales de todos los grupos.
        /// </summary>
        public void ClearAll() {
            foreach (var group in _overlayGroups.Values) {
                foreach (var marker in group) {
                    _mapService.Map.Markers.Remove(marker);
                }
            }
            _overlayGroups.Clear();

            // Notificamos que se limpiaron todas las capas
            OnGroupsChanged?.Invoke(this, EventArgs.Empty);
        }

        private void AddMarkerToGroup(string groupId, GMapMarker marker) {
            _mapService.Map.Markers.Add(marker);
            _overlayGroups[groupId].Add(marker);
        }

        private void EnsureGroupExists(string groupId) {
            if (!_overlayGroups.ContainsKey(groupId)) {
                _overlayGroups[groupId] = new List<GMapMarker>();
            }
        }

        private Border CreateDistanceBadge(string text) {
            return new Border {
                Child = new TextBlock {
                    Text = text,
                    Foreground = SystemColors.InfoTextBrush,
                    FontFamily = new FontFamily("Segoe UI"),
                    FontSize = 11,
                    FontWeight = FontWeights.SemiBold
                },
                Background = SystemColors.InfoBrush,
                BorderBrush = SystemColors.WindowFrameBrush,
                BorderThickness = new Thickness(1),
                Padding = new Thickness(4, 2, 4, 2),
                CornerRadius = new CornerRadius(2),
                Effect = new DropShadowEffect {
                    BlurRadius = 3,
                    ShadowDepth = 1,
                    Opacity = 0.5,
                    Direction = 315
                }
            };
        }
    }
}
