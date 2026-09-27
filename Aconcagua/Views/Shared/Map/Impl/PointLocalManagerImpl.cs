using Aconcagua.Core.Geo;
using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Aconcagua.Views.Shared.Map.Controls;
using GMap.NET;
using GMap.NET.WindowsPresentation;
using Microsoft.Extensions.DependencyInjection;
using System.Diagnostics;
using System.Windows.Input;

namespace Aconcagua.Views.Shared.Map.Impl {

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

    public class PointLocalManagerImpl : PointLocalManager {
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
                if (_s != null && _s.Marker.Shape is MapNodeControl newControl) {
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

        private bool _isDraggingNode = false;
        private ManageablePoint? _draggedPoint = null;

        public PointLocalManagerImpl() {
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
                if (this.Selected != null && this.CreationMode) {
                    await DeletePoint(this.Selected);
                }
            }
        }

        private async void _viaLocalController_StateChanged(object? sender, Models.Map.Via? e) {
            /*if (e != null) {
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
                                    pl.Report((int)Math.Round(((double)processed / (double)total) * 100));
                                    await Task.Delay(1);
                                }
                            });
                        })
                        .RunAsync();
                });
            } //*/
        }

        private void _mapService_MouseMove(object sender, MouseEventArgs e) {

            var mousePos = e.GetPosition(_mapService.Map);
            var mouseLatLng = _mapService.Map.FromLocalToLatLng((int)mousePos.X, (int)mousePos.Y);
            if (_isDraggingNode && _draggedPoint != null) {

                _draggedPoint.Data.Latitude = mouseLatLng.Lat;
                _draggedPoint.Data.Longitude = mouseLatLng.Lng;
                _draggedPoint.Marker.Position = mouseLatLng;

                foreach (var nav in _draggedPoint.Navigables) {
                    UpdateRouteVisual(nav.Route, mouseLatLng, new PointLatLng(nav.Data.TargetNode.Latitude, nav.Data.TargetNode.Longitude));
                }
                foreach (var walk in _draggedPoint.Walkables) {
                    UpdateRouteVisual(walk.Route, mouseLatLng, new PointLatLng(walk.Data.Target.Latitude, walk.Data.Target.Longitude));
                }

                var incoming = GetIncomingEdges(_draggedPoint.Data.Id);
                foreach (var incNav in incoming.Navigables) {
                    UpdateRouteVisual(incNav.Edge.Route, new PointLatLng(incNav.Origin.Data.Latitude, incNav.Origin.Data.Longitude), mouseLatLng);
                }
                foreach (var incWalk in incoming.Walkables) {
                    UpdateRouteVisual(incWalk.Edge.Route, new PointLatLng(incWalk.Origin.Data.Latitude, incWalk.Origin.Data.Longitude), mouseLatLng);
                }

                return;
            }

            if (!CreationMode || Selected == null) {
                ClearDynamicRoute();
                return;
            }

            var color = (_viaLocalController.Current?.IsNavigable ?? true) ? System.Windows.Media.Brushes.Cyan : System.Windows.Media.Brushes.Yellow;
            var text = (_viaLocalController.Current?.IsNavigable ?? true) ? $" · C:{this.Capacity}" : "";

            var mousePosCreation = e.GetPosition(_mapService.Map);
            var mouseLatLngCreation = _mapService.Map.FromLocalToLatLng((int)mousePosCreation.X, (int)mousePosCreation.Y);
            var originLatLng = new PointLatLng(Selected.Data.Latitude, Selected.Data.Longitude);

            this.MapDistance = new Distance(GeoCalculator.GetDistance(originLatLng, mouseLatLngCreation));
            var distanceText = this.MapDistance.ToString();

            if (_dynamicRoute != null) _mapService.Map.Markers.Remove(_dynamicRoute);
            if (_distanceMarker != null) _mapService.Map.Markers.Remove(_distanceMarker);

            _dynamicRoute = new GMapRoute(new List<PointLatLng> { originLatLng, mouseLatLngCreation }) {
                Shape = new System.Windows.Shapes.Path {
                    Stroke = color,
                    StrokeThickness = 2,
                    StrokeDashArray = new System.Windows.Media.DoubleCollection { 4, 2 },
                    IsHitTestVisible = false
                },
                ZIndex = 20
            };

            _distanceMarker = new GMapMarker(mouseLatLngCreation) {
                Shape = new System.Windows.Controls.Border {
                    Background = System.Windows.Media.Brushes.Black,
                    Padding = new System.Windows.Thickness(4, 2, 4, 2),
                    CornerRadius = new System.Windows.CornerRadius(3),
                    IsHitTestVisible = false,
                    Child = new System.Windows.Controls.TextBlock {
                        Text = $"{distanceText} · {_viaLocalController.Current?.Name ?? "N/A"}{text}",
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


        private void UpdateRouteVisual(GMapRoute route, PointLatLng origin, PointLatLng target) {
            if (route == null) return;

            route.Points.Clear();
            route.Points.Add(origin);
            route.Points.Add(target);

            _mapService.Map.Markers.Remove(route);
            _mapService.Map.Markers.Add(route);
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
            if (CreationMode) {
                if (e != null) {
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
                IsCompact = _mapService.Map.Zoom < 16,
                ToolTip = $"ID: {data.Id}"
            };

            var marker = new GMapMarker(position) {
                Shape = nodeControl,
                ZIndex = 15,
                Offset = new System.Windows.Point(-6, -6) // Tamaño total 12x12. 
            };

            _mapService.Map.Markers.Add(marker);
            return marker;
        }

        [Obsolete]
        private async void OnPointLeftClicked__Online(object sender, MouseButtonEventArgs e, ManageablePoint mp) {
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
                if (this._viaLocalController.Current.IsNavigable) {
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
                if (this._viaLocalController.Current.IsWalkable) {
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


        private async Task FinishDraggingAsync(ManageablePoint mp) {
            long nodeId = mp.Data.Id;
            var nodeLatLng = new PointLatLng(mp.Data.Latitude, mp.Data.Longitude);

            foreach (var nav in mp.Navigables) {
                var targetLatLng = new PointLatLng(nav.Data.TargetNode.Latitude, nav.Data.TargetNode.Longitude);
                nav.Data.Distance = GeoCalculator.GetDistance(nodeLatLng, targetLatLng) * 1000;
            }
            foreach (var walk in mp.Walkables) {
                var targetLatLng = new PointLatLng(walk.Data.Target.Latitude, walk.Data.Target.Longitude);
                walk.Data.Distance = GeoCalculator.GetDistance(nodeLatLng, targetLatLng) * 1000;
            }

            var incoming = GetIncomingEdges(nodeId);
            foreach (var incNav in incoming.Navigables) {
                var originLatLng = new PointLatLng(incNav.Origin.Data.Latitude, incNav.Origin.Data.Longitude);
                incNav.Edge.Data.Distance = GeoCalculator.GetDistance(originLatLng, nodeLatLng) * 1000;
            }
            foreach (var incWalk in incoming.Walkables) {
                var originLatLng = new PointLatLng(incWalk.Origin.Data.Latitude, incWalk.Origin.Data.Longitude);
                incWalk.Edge.Data.Distance = GeoCalculator.GetDistance(originLatLng, nodeLatLng) * 1000;
            }

            await _tqs.RunTaskAsync("Guardando nueva ubicación", async (progress, token) => {
                if (nodeId > 0) {
                    await _tqs.RunTaskAsync("Actualizando nodo en el servidor", async (p1, t) => {
                        await _pointService.Edit(nodeId, new PointUpdateRequest {
                            Latitude = mp.Data.Latitude,
                            Longitude = mp.Data.Longitude
                        })
                        .ReportProgress(p1)
                        .WithCancellation(token)
                        .RunAsync();
                        p1.Report(100);
                        await Task.Delay(1);
                    });
                }

                progress.Report(20);
                await Task.Delay(1);

                // Actualizar aristas SALIENTES del server
                var navs = mp.Navigables.Where(n => n.Data.Id > 0);
                double tn = navs.Count();
                double c1 = 0;
                foreach (var nav in navs) {
                    await _tqs.RunTaskAsync($"Actualizando aristas navegables salientes ({++c1}/{tn})", async (p1, t) => {
                        await _pointService
                            .UpdateNavigableDistance(nav.Data.Id, nav.Data.Distance)
                            .WithCancellation(t)
                            .ReportProgress(p1)
                            .RunAsync();
                        p1.Report(100);
                        await Task.Delay(1);
                    });
                    progress.Report((int)Math.Round(20 + 20 * (c1 / tn)));
                    await Task.Delay(1);
                }

                var walks = mp.Walkables.Where(w => w.Data.Id > 0);
                double tw = walks.Count();
                double c2 = 0;
                foreach (var walk in walks) {
                    await _tqs.RunTaskAsync($"Actualizando aristas terrestres salientes ({++c2}/{tw})", async (p1, t) => {
                        await _pointService
                            .UpdateWalkableDistance(walk.Data.Id, walk.Data.Distance)
                            .WithCancellation(t)
                            .ReportProgress(p1)
                            .RunAsync();
                        p1.Report(100);
                        await Task.Delay(1);
                    });
                    progress.Report((int)Math.Round(40 + 20 * (c2 / tw)));
                    await Task.Delay(1);
                }

                var innavs = incoming.Navigables.Where(n => n.Edge.Data.Id > 0);
                double inn = innavs.Count();
                double c3 = 0;
                foreach (var incNav in innavs) {
                    await _tqs.RunTaskAsync($"Actualizando aristas navegables entrantes ({++c3}/{inn})", async (p1, t) => {
                        await _pointService
                            .UpdateNavigableDistance(incNav.Edge.Data.Id, incNav.Edge.Data.Distance)
                            .WithCancellation(t)
                            .ReportProgress(p1)
                            .RunAsync();
                        p1.Report(100);
                        await Task.Delay(1);
                    });
                    progress.Report((int)Math.Round(60 + 20 * (c3 / inn)));
                    await Task.Delay(1);
                }
                var inws = incoming.Walkables.Where(w => w.Edge.Data.Id > 0);
                double inw = inws.Count();
                double c4 = 0;
                foreach (var incWalk in inws) {
                    await _tqs.RunTaskAsync($"Actualizando aristas navegables entrantes ({++c4}/{inw})", async (p1, t) => {
                        await _pointService
                            .UpdateWalkableDistance(incWalk.Edge.Data.Id, incWalk.Edge.Data.Distance)
                            .WithCancellation(t)
                            .ReportProgress(p1)
                            .RunAsync();
                        p1.Report(100);
                        await Task.Delay(1);
                    });
                    progress.Report((int)Math.Round(80 + 20 * (c4 / inw)));
                    await Task.Delay(1);
                }
            });
        }


        private async void OnPointLeftClicked(object sender, MouseButtonEventArgs e, ManageablePoint mp) {
            e.Handled = true;
            this._mapService.Map.Focus();

            if (e.ClickCount == 2) {
                if (_isDraggingNode && _draggedPoint?.Data.Id == mp.Data.Id) {
                    // Estaba arrastrándose -> Lo soltamos
                    var mpToSave = _draggedPoint;

                    _isDraggingNode = false;
                    _draggedPoint = null;

                    // Llamada para recalcular distancias y guardar
                    _ = FinishDraggingAsync(mpToSave);

                } else if (!this.CreationMode) {
                    // No estaba arrastrándose -> Lo agarramos (solo si no estamos creando rutas)
                    _isDraggingNode = true;
                    _draggedPoint = mp;
                    this.Selected = mp;
                }
                return;
            }

            // Deseleccionar
            if (this.Selected?.Data.Id == mp.Data.Id) {
                this.Selected = null;
                return;
            }


            // Seleccionar
            if (this.Selected == null || !this.CreationMode) {
                this.Selected = mp;

                return;
            }

            // Vincular nodo seleccionado con nodo clickeado. TODO: Gestionar acá aristas Walkable
            if (this.CreationMode && this._viaLocalController.Current != null) {
                double distance = this.MapDistance.Meters ?? 0;
                string viaId = this._viaLocalController.Current.Id.ToString();

                if (this._viaLocalController.Current.IsNavigable) {
                    var nav = new Navigable { Id = GenerateLocalId(), TargetNode = mp.Data, Distance = distance, Via = viaId, Depth = 100, Capacity = this.Capacity };
                    this.Selected.Data.NavigableRoutes.Add(nav);

                    var navColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff"));
                    var routeMarker = DrawRoute(this.Selected.Data, mp.Data, navColor);
                    this.Selected.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                }

                if (this._viaLocalController.Current.IsWalkable) {
                    var walk = new Walkable { Id = GenerateLocalId(), Target = mp.Data, Distance = distance, Via = viaId };
                    this.Selected.Data.WalkableRoutes.Add(walk);

                    var walkColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b"));
                    var routeMarker = DrawRoute(this.Selected.Data, mp.Data, walkColor);
                    this.Selected.Walkables.Add(new ManageableWalkable { Data = walk, Route = routeMarker });
                }

                this.Selected = mp;
                return;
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
                    StrokeThickness = 3//,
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

                if (memory != null && !NeedsUpdate(downloaded, memory.Data)) {
                    return memory;
                }

                var mp = new ManageablePoint() { Data = downloaded, Marker = DrawMarker(downloaded) };

                if (memory != null) {
                    _mapService.Map.Markers.Remove(memory.Marker); // Borrar nodo viejo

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
                var n = _mapService.Map.ViewArea.Top;
                var s = _mapService.Map.ViewArea.Bottom;
                var w = _mapService.Map.ViewArea.Left;
                var e = _mapService.Map.ViewArea.Right;
                await _pointService
                .FindInArea(n, s, w, e)
                .Ok(async (list) => {
                    double total = list.Count;
                    double c = 0;
                    await _tqs.RunTaskAsync($"Renderizando nodos", async (p, t) => {
                        foreach (var item in list) {
                            AddOrUpdate(item);
                            c++;
                            p.Report((int)Math.Round(100 * (c / (total))));
                            await Task.Delay(1);
                        }
                    });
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

        [Obsolete]
        public async Task DeleteOnlinePoint(ManageablePoint mp) {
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

        public async Task DeletePoint(ManageablePoint mp) {
            if (mp == null || !this.CreationMode) return;

            long nodeId = mp.Data.Id;

            if (nodeId < 0) {
                RemoveNodeLocally(mp);
            } else {
                await _tqs.RunTaskAsync($"Eliminando nodo", async (progress, token) => {
                    await _pointService
                        .Delete(nodeId)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok((_i) => {
                            System.Windows.Application.Current.Dispatcher.Invoke(() => {
                                RemoveNodeLocally(mp);
                            });
                        })
                        .RunAsync();
                });
            }
        }

        private void RemoveNodeLocally(ManageablePoint mp) {
            long nodeId = mp.Data.Id;

            if (mp.Marker != null) {
                _mapService.Map.Markers.Remove(mp.Marker);
            }

            // Borrar aristas SALIENTES
            foreach (var nav in mp.Navigables) {
                if (nav.Route != null) _mapService.Map.Markers.Remove(nav.Route);
            }
            foreach (var walk in mp.Walkables) {
                if (walk.Route != null) _mapService.Map.Markers.Remove(walk.Route);
            }

            // Borrar aristas ENTRANTES
            var incoming = GetIncomingEdges(nodeId);

            foreach (var incNav in incoming.Navigables) {
                if (incNav.Edge.Route != null) _mapService.Map.Markers.Remove(incNav.Edge.Route);
                incNav.Origin.Navigables.Remove(incNav.Edge);
                incNav.Origin.Data.NavigableRoutes.Remove(incNav.Edge.Data);
            }

            foreach (var incWalk in incoming.Walkables) {
                if (incWalk.Edge.Route != null) _mapService.Map.Markers.Remove(incWalk.Edge.Route);
                incWalk.Origin.Walkables.Remove(incWalk.Edge);
                incWalk.Origin.Data.WalkableRoutes.Remove(incWalk.Edge.Data);
            }

            Points.Remove(nodeId);

            if (this.Selected?.Data.Id == nodeId) {
                this.Selected = null;
            }
        }

        private long GenerateLocalId() {
            return -DateTime.UtcNow.Ticks;
        }

        public Task CreatePoint(PointLatLng position) {
            long newId = GenerateLocalId();
            var newPoint = new Point {
                Id = newId,
                Latitude = position.Lat,
                Longitude = position.Lng
            };

            var targetMp = AddOrUpdate(newPoint);

            if (Selected != null && _viaLocalController.Current != null) {
                double distance = this.MapDistance.Meters ?? 0;
                string viaId = _viaLocalController.Current.Id.ToString();

                if (_viaLocalController.Current.IsNavigable) {
                    var nav = new Navigable { Id = GenerateLocalId(), TargetNode = newPoint, Distance = distance, Via = viaId, Depth = 100, Capacity = this.Capacity };
                    Selected.Data.NavigableRoutes.Add(nav);

                    var navColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff"));
                    var routeMarker = DrawRoute(Selected.Data, newPoint, navColor);
                    Selected.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                }
                if (_viaLocalController.Current.IsWalkable) {
                    var walk = new Walkable { Id = GenerateLocalId(), Target = newPoint, Distance = distance, Via = viaId };
                    Selected.Data.WalkableRoutes.Add(walk);

                    var walkColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b"));
                    var routeMarker = DrawRoute(Selected.Data, newPoint, walkColor);
                    Selected.Walkables.Add(new ManageableWalkable { Data = walk, Route = routeMarker });
                }
            }

            this.Selected = targetMp;
            return Task.CompletedTask;
        }

        [Obsolete]
        public async Task CreatePoint__Online(PointLatLng position) {
            if (Selected != null && _viaLocalController.Current != null) {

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

        public async Task ClearLocalData() {
            await _tqs.RunTaskAsync("Limpiando red local", async (p, t) => {
                await System.Windows.Application.Current.Dispatcher.InvokeAsync(async () => {
                    if (Selected != null && Selected.Data.Id < 0) {
                        Selected = null;
                    }
                    ClearDynamicRoute();

                    var pointsToRemove = new List<long>();
                    double total = Points.Count;
                    double c = 0;
                    foreach (var (pointId, manageablePoint) in Points) {
                        var navsToRemove = manageablePoint.Navigables
                            .Where(n => n.Data.Id < 0)
                            .ToList();

                        foreach (var nav in navsToRemove) {
                            if (nav.Route != null) {
                                _mapService.Map.Markers.Remove(nav.Route);
                            }
                            manageablePoint.Data.NavigableRoutes.Remove(nav.Data);
                            manageablePoint.Navigables.Remove(nav);
                        }

                        var walksToRemove = manageablePoint.Walkables
                            .Where(w => w.Data.Id < 0)
                            .ToList();

                        foreach (var walk in walksToRemove) {
                            if (walk.Route != null) {
                                _mapService.Map.Markers.Remove(walk.Route);
                            }
                            manageablePoint.Data.WalkableRoutes.Remove(walk.Data);
                            manageablePoint.Walkables.Remove(walk);
                        }

                        if (pointId < 0) {
                            pointsToRemove.Add(pointId);
                        }

                        c++;
                        p.Report((int)Math.Round(90 * (c / (total))));
                        await Task.Delay(1);
                    }

                    foreach (var id in pointsToRemove) {
                        if (Points.TryGetValue(id, out var mp)) {
                            if (mp.Marker != null) {
                                _mapService.Map.Markers.Remove(mp.Marker);
                            }
                            foreach (var nav in mp.Navigables) {
                                if (nav.Route != null) _mapService.Map.Markers.Remove(nav.Route);
                            }
                            foreach (var walk in mp.Walkables) {
                                if (walk.Route != null) _mapService.Map.Markers.Remove(walk.Route);
                            }
                            Points.Remove(id);

                        }
                    }

                    p.Report(100);
                    await Task.Delay(1);
                });
            });
        }

        public (List<(ManageablePoint Origin, ManageableNavigable Edge)> Navigables,
        List<(ManageablePoint Origin, ManageableWalkable Edge)> Walkables)
            GetIncomingEdges(long targetId) {
            var incNav = new List<(ManageablePoint, ManageableNavigable)>();
            var incWalk = new List<(ManageablePoint, ManageableWalkable)>();

            foreach (var mp in Points.Values) {

                foreach (var nav in mp.Navigables) {
                    if (nav.Data.TargetNode.Id == targetId) {
                        incNav.Add((mp, nav));
                    }
                }

                foreach (var walk in mp.Walkables) {
                    if (walk.Data.Target.Id == targetId) {
                        incWalk.Add((mp, walk));
                    }
                }
            }

            return (incNav, incWalk);
        }


        private void StopDragging() {
            if (_isDraggingNode && _draggedPoint != null) {
                _draggedPoint.Marker.Shape.ReleaseMouseCapture();
                _isDraggingNode = false;
                _draggedPoint = null;
            }
        }

    }
}
