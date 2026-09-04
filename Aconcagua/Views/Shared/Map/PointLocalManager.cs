using Aconcagua.Core.Geo;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Aconcagua.Views.Shared.Map.Controls;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows.Input;
using System.Windows.Shapes;

namespace Aconcagua.Views.Shared.Map {

    public class ManageableNavigable {
        public Navigable Data { get; set; }
        public GMapRoute Route { get; set; }
    }

    public class ManageableWalkable {
        public Walkable Data { get; set; }
        public GMapRoute Route { get; set; }
    }

    public class ManageablePoint {
        public Point Data { get; set; }
        public GMapMarker Marker { get; set; }
        public List<ManageableNavigable> Navigables { get; set; } = new List<ManageableNavigable>();
        public List<ManageableWalkable> Walkables { get; set; } = new List<ManageableWalkable>();
        public ManageablePoint() { }
    }

    public class PointLocalManager {
        private readonly PointService _pointService;
        private readonly MapService _mapService;
        private readonly TaskQueueService _tqs;
        private readonly ViaLocalController _viaLocalController;

        public Dictionary<long, ManageablePoint> Points { get; set; } = new Dictionary<long, ManageablePoint>();

        private ManageablePoint? _s = null;
        public ManageablePoint? Selected {
            get { return _s; }
            set {
                if (_s != null && _s.Marker.Shape is MapNodeControl oldControl) {
                    oldControl.IsSelected = false;
                }
                _s = value;
                if (_s == null) ClearDynamicRoute();
                if(_s != null && _s.Marker.Shape is MapNodeControl newControl) {
                    _mapService.Map.CenterPosition = _s.Marker.Position;
                    newControl.IsSelected = true;
                }
                OnSelectionChanged?.Invoke(this, value);
            }
        }
        public event EventHandler<ManageablePoint?> OnSelectionChanged;



        private GMapRoute? _dynamicRoute;
        private GMapMarker? _distanceMarker;

        private Distance _distance = new Distance(0);
        public Distance MapDistance {
            get { return _distance; }
            set {
                _distance = value;
            }
        }

        private int _capacity = 0;
        public int Capacity {
            get { return _capacity; }
            set {
                _capacity = value;
                OnCapacityChanged?.Invoke(this, value);
            }
        }
        public event EventHandler<int>? OnCapacityChanged;


        private bool _cm = false;
        public bool CreationMode {
            get { return _cm; }
            set {
                _cm = value;
                if (!_cm) ClearDynamicRoute();
                OnCreationModeStateChanged?.Invoke(this, value);
            }
        }
        public event EventHandler<bool>? OnCreationModeStateChanged;


        public PointLocalManager() {
            this._pointService = Aconcagua.App.ServiceProvider.GetService<PointService>()!;
            this._mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
            this._tqs = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
            this._viaLocalController = Aconcagua.App.ServiceProvider.GetService<ViaLocalController>()!;


            this._viaLocalController.StateChanged += _viaLocalController_StateChanged;
            this._mapService.OnDoubleClick += _mapService_OnDoubleClick;
            this._mapService.MouseMove += _mapService_MouseMove;
            this._mapService.PreviewKeyDown += Map_PreviewKeyDown;

            this._mapService.MapZoomChanged += _mapService_MapZoomChanged;

        }

        private void _mapService_MapZoomChanged() {
            bool isCompactMode = _mapService.Map.Zoom < 16;
            foreach (var manageablePoint in Points.Values) {
                if (manageablePoint.Marker.Shape is MapNodeControl nodeControl) {
                    nodeControl.IsCompact = isCompactMode;
                }
            }
        }

        private async void Map_PreviewKeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Delete) {
                Debug.WriteLine("Supr key detected");
                if (this.Selected != null && this.CreationMode) {
                    Debug.WriteLine("Can delete current node");
                    await DeletePoint(this.Selected);
                }
            }
        }

        private async void _viaLocalController_StateChanged(object? sender, Models.Map.Via? e) {
            if(e != null) {
                await _tqs.RunTaskAsync($"Descargando nodos de {e.PrettyName}", async (progress, token) => {
                    await _pointService
                        .ListByVia(e.Id)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(async (nodes) => {
                            await _tqs.RunTaskAsync($"Renderizando nodos de {e.PrettyName}", async (pl, token) => {
                                double total = nodes.Count;
                                double processed = 0;
                                foreach (var item in nodes) {
                                    AddOrUpdate(item);
                                    processed++;
                                    pl.Report((int)Math.Round(((double)processed / (double)total)*100));
                                    await Task.Delay(1);
                                }
                            });
                        })
                        .RunAsync();
                });
            }
        }

        private void _mapService_MouseMove(object sender, MouseEventArgs e) {
            if (!CreationMode || Selected == null) {
                ClearDynamicRoute();
                return;
            }

            var color = (_viaLocalController.Current?.IsNavigable?? true) ? System.Windows.Media.Brushes.Cyan : System.Windows.Media.Brushes.Yellow;
            var text = (_viaLocalController.Current?.IsNavigable ?? true) ? $" · C:{this.Capacity}" : "";


            var mousePos = e.GetPosition(_mapService.Map);
            var mouseLatLng = _mapService.Map.FromLocalToLatLng((int)mousePos.X, (int)mousePos.Y);
            var originLatLng = new PointLatLng(Selected.Data.Latitude, Selected.Data.Longitude);

            this.MapDistance = new Distance(GeoCalculator.GetDistance(originLatLng, mouseLatLng));
            var distanceText = this.MapDistance.ToString();

            if (_dynamicRoute != null) _mapService.Map.Markers.Remove(_dynamicRoute);
            if (_distanceMarker != null) _mapService.Map.Markers.Remove(_distanceMarker);

            _dynamicRoute = new GMapRoute(new List<PointLatLng> { originLatLng, mouseLatLng }) {
                Shape = new System.Windows.Shapes.Path {
                    Stroke = color,
                    StrokeThickness = 2,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection { 4, 2 },
                    IsHitTestVisible = false
                },
                ZIndex = 20
            };

            _distanceMarker = new GMapMarker(mouseLatLng) {
                Shape = new System.Windows.Controls.Border {
                    Background = System.Windows.Media.Brushes.Black,
                    Padding = new System.Windows.Thickness(4, 2, 4, 2),
                    CornerRadius = new System.Windows.CornerRadius(3),
                    IsHitTestVisible = false,
                    Child = new System.Windows.Controls.TextBlock {
                        Text = $"{distanceText} · {_viaLocalController.Current?.Name?? "N/A"}{text}",
                        Foreground = System.Windows.Media.Brushes.White,
                        FontSize = 12
                    }
                },
                Offset = new System.Windows.Point(15, -25),
                ZIndex = 30
            };

            _mapService.Map.Markers.Add(_dynamicRoute);
            _mapService.Map.Markers.Add(_distanceMarker);
        }
        private void ClearDynamicRoute() {
            if (_dynamicRoute != null) {
                _mapService.Map.Markers.Remove(_dynamicRoute);
                _dynamicRoute = null;
            }
            if (_distanceMarker != null) {
                _mapService.Map.Markers.Remove(_distanceMarker);
                _distanceMarker = null;
            }
        }

        private async void _mapService_OnDoubleClick(object? sender, PointLatLng? e) {
            if(CreationMode){
                if(e != null){
                    PointLatLng f = (PointLatLng)e!;
                    await CreatePoint(f);
                }
            }
        }


        public ManageablePoint? FindPointInMemory(long id) {
            return Points.GetValueOrDefault(id);
        }


        public GMapMarker DrawMarker(Point data) {
            var position = new PointLatLng(data.Latitude, data.Longitude);
            var nodeControl = new MapNodeControl() {
                IsCompact = _mapService.Map.Zoom < 16
            };

            var marker = new GMapMarker(position) {
                Shape = nodeControl,
                ZIndex = 15,
                Offset = new System.Windows.Point(-6, -6) // Tamaño total 12x12. 
            };

            _mapService.Map.Markers.Add(marker);
            return marker;
        }

        private async void OnPointLeftClicked(object sender, MouseButtonEventArgs e, ManageablePoint mp) {
            e.Handled = true;

            // Deseleccionar
            if (this.Selected?.Data.Id == mp.Data.Id) {
                this.Selected = null;
                return;
            }

            this._mapService.Map.Focus();

            // Seleccionar
            if (this.Selected == null || !this.CreationMode) {
                this.Selected = mp;

                return;
            }

            // Vincular nodo seleccionado con nodo clickeado. TODO: Gestionar acá aristas Walkable
            if (this.CreationMode && this._viaLocalController.Current != null) {
                var originId = this.Selected.Data.Id;
                var targetId = mp.Data.Id;

                var distance = this.MapDistance.Meters;
                double depth = 100;
                string via = this._viaLocalController.Current.Id.ToString();
                if(this._viaLocalController.Current.IsNavigable){
                    var request = new NavigableConnectionRequest() {
                        Depth = depth,
                        Capacity = this.Capacity,
                        Distance = distance ?? 0,
                        TargetId = targetId
                    };
                    await _tqs.RunTaskAsync($"Conectando nodos por agua", async (progress, token) => {
                        await _pointService
                        .ConnectNavigable(originId, request)
                        .Ok(point => {
                            AddOrUpdate(point);
                            this.Selected = mp;
                        })
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .RunAsync();
                    });
                }
                if(this._viaLocalController.Current.IsWalkable) {
                    var request = new WalkableConnectionRequest() {
                        Distance = distance ?? 0,
                        TargetId = targetId
                    };
                    await _tqs.RunTaskAsync($"Conectando nodos por tierra", async (progress, token) => {
                        await _pointService
                        .ConnectWalkable(originId, request)
                        .Ok(point => {
                            AddOrUpdate(point);
                            this.Selected = mp;
                        })
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .RunAsync();
                    });
                }
            }
        }

        public GMapRoute DrawRoute(Point origin, CommonPoint target, System.Windows.Media.SolidColorBrush color) {
            var points = new List<PointLatLng> {
                new PointLatLng(origin.Latitude, origin.Longitude),
                new PointLatLng(target.Latitude, target.Longitude)
            };

            var route = new GMapRoute(points) {
                Shape = new System.Windows.Shapes.Path {
                    Stroke = color,
                    StrokeThickness = 3 //,
                    // StrokeDashArray = new System.Windows.Media.DoubleCollection { 4, 2 }
                },
                ZIndex = 10
            };

            _mapService.Map.Markers.Add(route);

            return route;
        }

        public bool NeedsUpdate(Point data, Point stored) {
            return stored.Latitude != data.Latitude 
                || stored.Longitude != data.Longitude
                || data.NavigableRoutes.Count > stored.NavigableRoutes.Count
                || data.WalkableRoutes.Count > stored.WalkableRoutes.Count;
        }

        public ManageablePoint? AddOrUpdate(Point downloaded) {
            if (downloaded == null) return null;
            return System.Windows.Application.Current.Dispatcher.Invoke(() => {
                var memory = FindPointInMemory(downloaded.Id);

                // Si existe y no requiere actualización, devolvemos el que ya está en memoria
                if (memory != null && !NeedsUpdate(downloaded, memory.Data)) {
                    return memory;
                }

                var mp = new ManageablePoint() { Data = downloaded, Marker = DrawMarker(downloaded) };

                // Si ya existía en memoria pero necesitaba actualización, limpiamos sus gráficos viejos
                if (memory != null) {
                    _mapService.Map.Markers.Remove(memory.Marker); // Borrar nodo viejo

                    // Borrar rutas viejas del mapa para no duplicar líneas
                    foreach (var nav in memory.Navigables) {
                        _mapService.Map.Markers.Remove(nav.Route);
                    }
                    foreach (var nav in memory.Walkables) {
                        _mapService.Map.Markers.Remove(nav.Route);
                    }
                }

                foreach (var nav in downloaded.NavigableRoutes) {
                    var navColor = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff")
                    );
                    var routeMarker = DrawRoute(downloaded, nav.TargetNode, navColor);
                    mp.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                    if (FindPointInMemory(nav.TargetNode.Id) == null) {
                        var targetAsPoint = new Point {
                            Id = nav.TargetNode.Id,
                            Latitude = nav.TargetNode.Latitude,
                            Longitude = nav.TargetNode.Longitude
                        };

                        AddOrUpdate(targetAsPoint);
                    }
                }

                foreach (var nav in downloaded.WalkableRoutes) {
                    var navColor = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b")
                    );
                    var routeMarker = DrawRoute(downloaded, nav.Target, navColor);
                    mp.Walkables.Add(new ManageableWalkable { Data = nav, Route = routeMarker });
                    if (FindPointInMemory(nav.Target.Id) == null) {
                        var targetAsPoint = new Point {
                            Id = nav.Target.Id,
                            Latitude = nav.Target.Latitude,
                            Longitude = nav.Target.Longitude
                        };

                        AddOrUpdate(targetAsPoint);
                    }
                }

                Points[downloaded.Id] = mp;

                mp.Marker.Shape.PreviewMouseLeftButtonDown += (sender, e) => OnPointLeftClicked(sender, e, mp);

                return mp;
            });
        }

        public async Task DownloadPoints() {

            await _tqs.RunTaskAsync($"Descargando nodos", async (progress, token) => {
                await _pointService
                .ListAll()
                .Ok(list => {
                    foreach (var item in list) {
                        AddOrUpdate(item);
                    }
                })
                .WithCancellation(token)
                .ReportProgress(progress)
                .RunAsync();
            });

        }

        public void Clear() {
            this.Points.Clear();
            this.Selected = null;
            this.CreationMode = false;
        }

        public async Task DeletePoint(ManageablePoint mp) {
            if (mp == null || !this.CreationMode) return;
            await _tqs.RunTaskAsync($"Eliminando nodo", async (progress, token) => {
                await _pointService
                    .Delete(mp.Data.Id)
                    .WithCancellation(token)
                    .ReportProgress(progress)
                    .Ok((_i) => {
                        _mapService.Map.Markers.Remove(mp.Marker);
                        foreach (var nav in mp.Navigables) {
                            _mapService.Map.Markers.Remove(nav.Route);
                        }
                        foreach (var nav in mp.Walkables) {
                            _mapService.Map.Markers.Remove(nav.Route);
                        }
                        Points.Remove(mp.Data.Id);
                        if (this.Selected?.Data.Id == mp.Data.Id) this.Selected = null;
                    })
                    .RunAsync();
            });
        }

        public async Task CreatePoint(PointLatLng position) {
            if(Selected != null && _viaLocalController.Current != null) {

                await _tqs.RunTaskAsync($"Creando y vinculando nodo", async (progress, token) => {
                    if (_viaLocalController.Current.IsNavigable) {
                        await _pointService
                            .CreatePointAndNavigable(Selected.Data.Id, new NavigablePointRequest() {
                                Capacity = this.Capacity,
                                Depth = 100,
                                Distance = this.MapDistance.Meters ?? 0,
                                Latitude = position.Lat,
                                Longitude = position.Lng,
                                Via = _viaLocalController.Current.Id.ToString()
                            })
                            .WithCancellation(token)
                            .ReportProgress(progress)
                            .Ok(res => {
                                var origin = AddOrUpdate(res.Origin);
                                var target = AddOrUpdate(res.Target);
                                this.Selected = target;
                            })
                            .RunAsync();
                    }
                    if (_viaLocalController.Current.IsWalkable) {
                        await _pointService
                            .CreatePointAndWalkable(Selected.Data.Id, new WalkablePointRequest() {
                                Distance = this.MapDistance.Meters ?? 0,
                                Latitude = position.Lat,
                                Longitude = position.Lng,
                                Via = _viaLocalController.Current.Id.ToString()
                            })
                            .WithCancellation(token)
                            .ReportProgress(progress)
                            .Ok(res => {
                                var origin = AddOrUpdate(res.Origin);
                                var target = AddOrUpdate(res.Target);
                                this.Selected = target;
                            })
                            .RunAsync();
                    }
                });
            } else {

                await _tqs.RunTaskAsync($"Creando nodo", async (progress, token) => {
                    await _pointService
                        .Create(new PointCreationRequest() {
                            Latitude = position.Lat,
                            Longitude = position.Lng
                        })
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(e => {
                            this.Selected = AddOrUpdate(e);
                        })
                        .RunAsync();
                });
            }
        }


    }
}
