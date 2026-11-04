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

    public class ManageableServiceable {
        public Serviceable Data { get; set; }
        public GMapRoute Route { get; set; }
        public ManageablePoint Origin { get; set; }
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
        public List<ManageableServiceable> Serviceables { get; set; } = new List<ManageableServiceable>();
        public ManageablePoint() { }
    }

    public class PointLocalManagerImpl : PointLocalManager {
        private readonly PointService _pointService;
        private readonly MapService _mapService;
        private readonly TaskQueueService _tqs;
        private readonly ViaLocalController _viaLocalController;
        private readonly RouteLocalRepository _routeLocalRepository;
        private readonly MarkerDesignRepository _markerDesignRepository;
        private readonly LocalMapRepository _localMapRepository;
        private CancellationTokenSource? _viewportRefreshCancellation;

        public Dictionary<long, ManageablePoint> Points { get; set; } = new Dictionary<long, ManageablePoint>();

        public int LastSequence { get; private set; }
        public bool SuspendRouteSynchronization { get; set; }

        public void SetLastSequence(int sequence) {
            LastSequence = Math.Max(LastSequence, sequence);
        }

        public int NextServiceableSequence() {
            return ++LastSequence;
        }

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

        private ManageableServiceable? _selectedServiceable;
        public ManageableServiceable? SelectedServiceable {
            get => _selectedServiceable;
            set {
                if (_selectedServiceable?.Route.Shape is System.Windows.Shapes.Path oldPath)
                    oldPath.StrokeThickness = 3;
                _selectedServiceable = value;
                if (_selectedServiceable?.Route.Shape is System.Windows.Shapes.Path newPath)
                    newPath.StrokeThickness = 5;
            }
        }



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
            this._routeLocalRepository = Aconcagua.App.ServiceProvider.GetService<RouteLocalRepository>()!;
            this._markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
            this._localMapRepository = Aconcagua.App.ServiceProvider.GetService<LocalMapRepository>()!;


            this._viaLocalController.StateChanged += _viaLocalController_StateChanged;
            this._mapService.OnDoubleClick += _mapService_OnDoubleClick;
            this._mapService.MouseMove += _mapService_MouseMove;
            this._mapService.PreviewKeyDown += Map_PreviewKeyDown;
            this._mapService.MapZoomChanged += _mapService_MapZoomChanged;
            this._mapService.PositionChanged += _ => ScheduleViewportRefresh();
            this._routeLocalRepository.OnRouteStateChanged += async (_, route) => {
                if (route == null) {
                    if (!SuspendRouteSynchronization) ClearServiceableRoutes();
                } else if (!SuspendRouteSynchronization) {
                    await loadRouteNodes();
                }
            };



        }


        

        private void _mapService_MapZoomChanged() {
            bool isCompactMode = _mapService.Map.Zoom < 16;
            foreach (var manageablePoint in Points.Values) {
                if (manageablePoint.Marker.Shape is MapNodeControl nodeControl) {
                    nodeControl.IsCompact = isCompactMode;
                }
            }
            ScheduleViewportRefresh();
        }

        private void ScheduleViewportRefresh() {
            _viewportRefreshCancellation?.Cancel();
            _viewportRefreshCancellation = new CancellationTokenSource();
            var token = _viewportRefreshCancellation.Token;
            _ = Task.Run(async () => {
                await Task.Delay(150, token);
                if (!token.IsCancellationRequested) {
                    await System.Windows.Application.Current.Dispatcher.InvokeAsync(RefreshViewport);
                }
            }, token).ContinueWith(_ => { }, TaskScheduler.Default);
        }

        private async void Map_PreviewKeyDown(object sender, KeyEventArgs e) {
            if (e.Key == Key.Delete) {
                if (this.SelectedServiceable != null && this.CreationMode) {
                    await DeleteServiceable(this.SelectedServiceable);
                } else if (this.Selected != null && this.CreationMode) {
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
                foreach (var serviceable in _draggedPoint.Serviceables) {
                    UpdateRouteVisual(serviceable.Route, mouseLatLng, serviceable.Data.TargetNode.Position);
                }

                var incoming = GetIncomingEdges(_draggedPoint.Data.Id);
                foreach (var incNav in incoming.Navigables) {
                    UpdateRouteVisual(incNav.Edge.Route, new PointLatLng(incNav.Origin.Data.Latitude, incNav.Origin.Data.Longitude), mouseLatLng);
                }
                foreach (var incWalk in incoming.Walkables) {
                    UpdateRouteVisual(incWalk.Edge.Route, new PointLatLng(incWalk.Origin.Data.Latitude, incWalk.Origin.Data.Longitude), mouseLatLng);
                }
                foreach (var incServiceable in incoming.Serviceables) {
                    UpdateRouteVisual(incServiceable.Edge.Route, new PointLatLng(incServiceable.Origin.Data.Latitude, incServiceable.Origin.Data.Longitude), mouseLatLng);
                }

                return;
            }

            if (!CreationMode || Selected == null) {
                ClearDynamicRoute();
                return;
            }

            var isServiceableMode = _routeLocalRepository.current != null;
            var color = isServiceableMode
                ? System.Windows.Media.Brushes.Red
                : ((_viaLocalController.Current?.IsNavigable ?? true) ? System.Windows.Media.Brushes.Cyan : System.Windows.Media.Brushes.Yellow);
            var text = isServiceableMode
                ? $" · Recorrido #{_routeLocalRepository.current!.Id} (solo serviceable)"
                : ((_viaLocalController.Current?.IsNavigable ?? true) ? $" · C:{this.Capacity}" : "");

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
                ZIndex = _markerDesignRepository.DocksOnTop ? 20 : 40
            };

            _distanceMarker = new GMapMarker(mouseLatLngCreation) {
                Shape = new System.Windows.Controls.Border {
                    Background = System.Windows.Media.Brushes.Black,
                    Padding = new System.Windows.Thickness(4, 2, 4, 2),
                    CornerRadius = new System.Windows.CornerRadius(3),
                    IsHitTestVisible = false,
                    Child = new System.Windows.Controls.TextBlock {
                        Text = $"{distanceText} · {(isServiceableMode ? "Serviceable" : _viaLocalController.Current?.Name ?? "N/A")}{text}",
                        Foreground = System.Windows.Media.Brushes.White,
                        FontSize = 12
                    }
                },
                Offset = new System.Windows.Point(15, -25),
                ZIndex = _markerDesignRepository.DocksOnTop ? 30 : 50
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
                ZIndex = _markerDesignRepository.DocksOnTop ? 25 : 40,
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
                if (this._routeLocalRepository.current != null) {
                    var request = new ServiceableRouteRequest {
                        Distance = distance ?? 0,
                        TargetId = targetId,
                        Via = via,
                        Sequence = NextServiceableSequence(),
                        Route = this._routeLocalRepository.current.Id.ToString()
                    };
                    await _tqs.RunTaskAsync($"Conectando nodos por recorrido", async (progress, token) => {
                        await _pointService
                        .ConnectRoute(originId, request)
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
            foreach (var serviceable in mp.Serviceables) {
                var targetLatLng = serviceable.Data.TargetNode.Position;
                serviceable.Data.Distance = GeoCalculator.GetDistance(nodeLatLng, targetLatLng) * 1000;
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
            foreach (var incServiceable in incoming.Serviceables) {
                var originLatLng = new PointLatLng(incServiceable.Origin.Data.Latitude, incServiceable.Origin.Data.Longitude);
                incServiceable.Edge.Data.Distance = GeoCalculator.GetDistance(originLatLng, nodeLatLng) * 1000;
            }

            _localMapRepository.Upsert(mp.Data);
            foreach (var origin in incoming.Navigables.Select(x => x.Origin)
                .Concat(incoming.Walkables.Select(x => x.Origin))
                .Concat(incoming.Serviceables.Select(x => x.Origin)).Distinct()) {
                _localMapRepository.Upsert(origin.Data);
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
            if (this.CreationMode && (this._viaLocalController.Current != null || this._routeLocalRepository.current != null)) {
                double distance = this.MapDistance.Meters ?? 0;
                string viaId = this._viaLocalController.Current?.Id.ToString() ?? "";

                if (this._routeLocalRepository.current == null && this._viaLocalController.Current?.IsNavigable == true) {
                    var nav = new Navigable { Id = GenerateLocalId(), TargetNode = mp.Data, Distance = distance, Via = viaId, Depth = 100, Capacity = this.Capacity };
                    this.Selected.Data.NavigableRoutes.Add(nav);

                    var navColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff"));
                    var routeMarker = DrawRoute(this.Selected.Data, mp.Data, navColor);
                    this.Selected.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                }

                if (this._routeLocalRepository.current == null && this._viaLocalController.Current?.IsWalkable == true) {
                    var walk = new Walkable { Id = GenerateLocalId(), Target = mp.Data, Distance = distance, Via = viaId };
                    this.Selected.Data.WalkableRoutes.Add(walk);

                    var walkColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b"));
                    var routeMarker = DrawRoute(this.Selected.Data, mp.Data, walkColor);
                    this.Selected.Walkables.Add(new ManageableWalkable { Data = walk, Route = routeMarker });
                }

                if (_routeLocalRepository.current != null) {
                    var origin = FindPointInMemory(this.Selected.Data.Id);
                    var target = FindPointInMemory(mp.Data.Id);
                    if (origin == null || target == null || !TryGetNavigableVia(origin, target, out var matchingNavigableVia)) {
                        ShowServiceableCreationError();
                        return;
                    }

                    var serviceable = new Serviceable {
                        Id = GenerateLocalId(),
                        Sequence = NextServiceableSequence(),
                        TargetNode = mp.Data,
                        Distance = distance,
                        Via = matchingNavigableVia,
                        Route = _routeLocalRepository.current.Id.ToString()
                    };
                    this.Selected.Data.ServiceableRoutes.Add(serviceable);
                    var routeMarker = DrawRoute(this.Selected.Data, mp.Data, System.Windows.Media.Brushes.Red);
                    var manageable = new ManageableServiceable { Data = serviceable, Route = routeMarker, Origin = this.Selected };
                    this.Selected.Serviceables.Add(manageable);
                    Points[this.Selected.Data.Id] = this.Selected;
                    AttachServiceableSelection(manageable);
                }

                this.Selected = mp;
                _localMapRepository.Upsert(this.Selected.Data);
                return;
            }
        }

        private bool TryGetNavigableVia(ManageablePoint origin, ManageablePoint target, out string via) {
            var outgoingNavigables = origin.Navigables
                .Select(n => n.Data)
                .Concat(origin.Data.NavigableRoutes)
                .GroupBy(n => n.Id)
                .Select(group => group.First());

            var matchingNavigable = outgoingNavigables
                .FirstOrDefault(n => n.TargetNode?.Id == target.Data.Id && !string.IsNullOrWhiteSpace(n.Via));

            if (matchingNavigable != null) {
                via = matchingNavigable.Via.Trim();
                return true;
            }

            var incomingNavigables = GetIncomingEdges(origin.Data.Id).Navigables
                .Where(edge => edge.Origin.Data.Id == target.Data.Id)
                .Select(edge => edge.Edge.Data);

            matchingNavigable = incomingNavigables
                .FirstOrDefault(n => n.TargetNode?.Id == origin.Data.Id && !string.IsNullOrWhiteSpace(n.Via));

            if (matchingNavigable != null) {
                via = matchingNavigable.Via.Trim();
                return true;
            }

            via = string.Empty;

            return false;
        }

        private void ShowServiceableCreationError() {
            System.Windows.MessageBox.Show(
                "No se puede crear la arista de recorrido porque no existe una arista navegable entre los nodos seleccionados con una vía válida.",
                "No se pudo crear la arista serviceable",
                System.Windows.MessageBoxButton.OK,
                System.Windows.MessageBoxImage.Warning);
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
                ZIndex = _markerDesignRepository.DocksOnTop ? 10 : 30
            };

            _mapService.Map.Markers.Add(route);

            return route;
        }

        private void AttachServiceableSelection(ManageableServiceable serviceable) {
            if (serviceable.Route.Shape is System.Windows.Shapes.Path path) {
                path.PreviewMouseLeftButtonDown += (sender, e) => {
                    e.Handled = true;
                    SelectedServiceable = SelectedServiceable == serviceable ? null : serviceable;
                };
            }
        }

        public bool NeedsUpdate(Point data, Point stored) {
            return stored.Latitude != data.Latitude
                || stored.Longitude != data.Longitude
                || data.NavigableRoutes.Count > stored.NavigableRoutes.Count
                || data.WalkableRoutes.Count > stored.WalkableRoutes.Count
                || data.ServiceableRoutes.Count > stored.ServiceableRoutes.Count;
        }

        public ManageablePoint? AddOrUpdate(Point downloaded) {
            if (downloaded == null) return null;
            return System.Windows.Application.Current.Dispatcher.Invoke(() => {
                var memory = FindPointInMemory(downloaded.Id);

                if (memory != null && !NeedsUpdate(downloaded, memory.Data)) {
                    return memory;
                }

                if (memory != null) {
                    downloaded = new Point {
                        Id = downloaded.Id,
                        Latitude = downloaded.Latitude,
                        Longitude = downloaded.Longitude,
                        NavigableRoutes = downloaded.NavigableRoutes
                            .Concat(memory.Data.NavigableRoutes.Where(existing =>
                                !downloaded.NavigableRoutes.Any(current => current.Id == existing.Id)))
                            .ToList(),
                        WalkableRoutes = downloaded.WalkableRoutes
                            .Concat(memory.Data.WalkableRoutes.Where(existing =>
                                !downloaded.WalkableRoutes.Any(current => current.Id == existing.Id)))
                            .ToList(),
                        ServiceableRoutes = downloaded.ServiceableRoutes.ToList()
                    };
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
                    foreach (var serviceable in memory.Serviceables) {
                        _mapService.Map.Markers.Remove(serviceable.Route);
                    }
                }

                foreach (var serviceable in downloaded.ServiceableRoutes) {
                    if (serviceable.Sequence <= 0) {
                        serviceable.Sequence = NextServiceableSequence();
                    }
                    SetLastSequence(serviceable.Sequence);
                }

                foreach (var nav in downloaded.NavigableRoutes) {
                    var navColor = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff")
                    );
                    var routeMarker = DrawRoute(downloaded, nav.TargetNode, navColor);
                    mp.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                }

                foreach (var serviceable in downloaded.ServiceableRoutes) {
                    var routeMarker = DrawRoute(downloaded, serviceable.TargetNode, System.Windows.Media.Brushes.Red);
                    routeMarker.ZIndex = _markerDesignRepository.DocksOnTop ? 11 : 31;
                    var manageable = new ManageableServiceable { Data = serviceable, Route = routeMarker, Origin = mp };
                    mp.Serviceables.Add(manageable);
                    AttachServiceableSelection(manageable);
                }

                foreach (var nav in downloaded.WalkableRoutes) {
                    var navColor = new System.Windows.Media.SolidColorBrush(
                        (System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b")
                    );
                    var routeMarker = DrawRoute(downloaded, nav.Target, navColor);
                    mp.Walkables.Add(new ManageableWalkable { Data = nav, Route = routeMarker });
                }

                Points[downloaded.Id] = mp;
                _localMapRepository.Upsert(downloaded);

                mp.Marker.Shape.PreviewMouseLeftButtonDown += (sender, e) => OnPointLeftClicked(sender, e, mp);
                

                return mp;
            });
        }

        public async Task loadRouteNodes() {
            if (_routeLocalRepository.current == null) return;

            await _tqs.RunTaskAsync($"Descargando nodos del recorrido #{_routeLocalRepository.current.Id}", async (progress, token) => {
                await _pointService
                    .LoadRouteServiceables(_routeLocalRepository.current.Id.ToString())
                    .Ok(async nodes => {
                        double total = nodes.Count;
                        double count = 0;
                        foreach (var node in nodes) {
                            AddOrUpdate(node);
                            count++;
                            progress.Report(total == 0 ? 100 : (int)Math.Round(100 * count / total));
                            await Task.Delay(1);
                        }
                    })
                    .WithCancellation(token)
                    .ReportProgress(progress)
                    .RunAsync();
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
                .Ok(list => {
                    foreach (var item in list) {
                        _localMapRepository.Upsert(item);
                    }
                    RefreshViewport();
                })
                .WithCancellation(token)
                .ReportProgress(progress)
                .RunAsync();
            });
        }

        private void RefreshViewport() {
            if (_mapService.Map == null) return;

            var area = _mapService.Map.ViewArea;
            var visible = _localMapRepository.GetInArea(area.Top, area.Bottom, area.Left, area.Right);
            var visibleIds = visible.Select(point => point.Id).ToHashSet();

            foreach (var point in visible) {
                AddOrUpdate(point);
            }

            foreach (var pointId in Points.Keys.Where(id => !visibleIds.Contains(id)).ToList()) {
                if (Points.TryGetValue(pointId, out var point)) {
                    RemovePointFromViewport(point);
                }
            }
        }

        private void RemovePointFromViewport(ManageablePoint point) {
            _mapService.Map.Markers.Remove(point.Marker);
            foreach (var nav in point.Navigables) _mapService.Map.Markers.Remove(nav.Route);
            foreach (var walk in point.Walkables) _mapService.Map.Markers.Remove(walk.Route);
            foreach (var serviceable in point.Serviceables) _mapService.Map.Markers.Remove(serviceable.Route);
            Points.Remove(point.Data.Id);
            if (Selected?.Data.Id == point.Data.Id) Selected = null;
            if (SelectedServiceable?.Origin.Data.Id == point.Data.Id) SelectedServiceable = null;
        }

        public void Clear() {
            this.Points.Clear();
            LastSequence = 0;
            this.Selected = null;
            this.SelectedServiceable = null;
            this.CreationMode = false;
        }

        private void ClearServiceableRoutes() {
            foreach (var manageablePoint in Points.Values) {
                foreach (var serviceable in manageablePoint.Serviceables) {
                    _mapService.Map.Markers.Remove(serviceable.Route);
                }

                manageablePoint.Serviceables.Clear();
                manageablePoint.Data.ServiceableRoutes.Clear();
            }

            SelectedServiceable = null;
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
            foreach (var serviceable in mp.Serviceables) {
                if (serviceable.Route != null) _mapService.Map.Markers.Remove(serviceable.Route);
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
            foreach (var incServiceable in incoming.Serviceables) {
                if (incServiceable.Edge.Route != null) _mapService.Map.Markers.Remove(incServiceable.Edge.Route);
                incServiceable.Origin.Serviceables.Remove(incServiceable.Edge);
                incServiceable.Origin.Data.ServiceableRoutes.Remove(incServiceable.Edge.Data);
            }

            Points.Remove(nodeId);

            if (this.Selected?.Data.Id == nodeId) {
                this.Selected = null;
            }
            if (SelectedServiceable?.Origin.Data.Id == nodeId) {
                SelectedServiceable = null;
            }
        }

        private async Task DeleteServiceable(ManageableServiceable serviceable) {
            if (serviceable == null) return;

            if (serviceable.Data.Id < 0) {
                RemoveServiceableLocally(serviceable);
                return;
            }

            await _tqs.RunTaskAsync("Eliminando arista de recorrido", async (progress, token) => {
                await _pointService
                    .DeleteServiceable(serviceable.Data.Id)
                    .WithCancellation(token)
                    .ReportProgress(progress)
                    .Ok(_ => RemoveServiceableLocally(serviceable))
                    .RunAsync();
            });
        }

        public async Task DeleteEdge(long originId, long edgeId, string edgeType) {
            var origin = FindPointInMemory(originId);
            if (origin == null) return;

            if (edgeType == "Navegable") {
                var edge = origin.Navigables.FirstOrDefault(item => item.Data.Id == edgeId);
                if (edge == null) return;
                if (edgeId < 0) {
                    RemoveNavigableLocally(origin, edge);
                    return;
                }

                await _tqs.RunTaskAsync("Eliminando arista navegable", async (progress, token) => {
                    await _pointService
                        .DeleteNavigable(edgeId)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(_ => RemoveNavigableLocally(origin, edge))
                        .RunAsync();
                });
            } else if (edgeType == "Peatonal") {
                var edge = origin.Walkables.FirstOrDefault(item => item.Data.Id == edgeId);
                if (edge == null) return;
                if (edgeId < 0) {
                    RemoveWalkableLocally(origin, edge);
                    return;
                }

                await _tqs.RunTaskAsync("Eliminando arista peatonal", async (progress, token) => {
                    await _pointService
                        .DeleteWalkable(edgeId)
                        .WithCancellation(token)
                        .ReportProgress(progress)
                        .Ok(_ => RemoveWalkableLocally(origin, edge))
                        .RunAsync();
                });
            } else if (edgeType == "Servicio") {
                var edge = origin.Serviceables.FirstOrDefault(item => item.Data.Id == edgeId);
                if (edge == null) return;
                await DeleteServiceable(edge);
            }
        }

        private void RemoveNavigableLocally(ManageablePoint origin, ManageableNavigable edge) {
            if (edge.Route != null) _mapService.Map.Markers.Remove(edge.Route);
            origin.Navigables.Remove(edge);
            origin.Data.NavigableRoutes.Remove(edge.Data);
            _localMapRepository.Upsert(origin.Data);
        }

        private void RemoveWalkableLocally(ManageablePoint origin, ManageableWalkable edge) {
            if (edge.Route != null) _mapService.Map.Markers.Remove(edge.Route);
            origin.Walkables.Remove(edge);
            origin.Data.WalkableRoutes.Remove(edge.Data);
            _localMapRepository.Upsert(origin.Data);
        }

        private void RemoveServiceableLocally(ManageableServiceable serviceable) {
            _mapService.Map.Markers.Remove(serviceable.Route);
            serviceable.Origin.Serviceables.Remove(serviceable);
            serviceable.Origin.Data.ServiceableRoutes.Remove(serviceable.Data);
            _localMapRepository.Upsert(serviceable.Origin.Data);
            if (SelectedServiceable == serviceable) SelectedServiceable = null;
        }

        private long GenerateLocalId() {
            return -DateTime.UtcNow.Ticks;
        }

        public Task CreatePoint(PointLatLng position) {
            if (Selected != null && _routeLocalRepository.current != null) {
                ShowServiceableCreationError();
                return Task.CompletedTask;
            }

            long newId = GenerateLocalId();
            var newPoint = new Point {
                Id = newId,
                Latitude = position.Lat,
                Longitude = position.Lng
            };

            var targetMp = AddOrUpdate(newPoint);

            if (Selected != null && (_viaLocalController.Current != null || _routeLocalRepository.current != null)) {
                double distance = this.MapDistance.Meters ?? 0;
                string viaId = _viaLocalController.Current.Id.ToString();

                if (_routeLocalRepository.current == null && _viaLocalController.Current.IsNavigable) {
                    var nav = new Navigable { Id = GenerateLocalId(), TargetNode = newPoint, Distance = distance, Via = viaId, Depth = 100, Capacity = this.Capacity };
                    Selected.Data.NavigableRoutes.Add(nav);

                    var navColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#2979ff"));
                    var routeMarker = DrawRoute(Selected.Data, newPoint, navColor);
                    Selected.Navigables.Add(new ManageableNavigable { Data = nav, Route = routeMarker });
                }
                if (_routeLocalRepository.current == null && _viaLocalController.Current.IsWalkable) {
                    var walk = new Walkable { Id = GenerateLocalId(), Target = newPoint, Distance = distance, Via = viaId };
                    Selected.Data.WalkableRoutes.Add(walk);

                    var walkColor = new System.Windows.Media.SolidColorBrush((System.Windows.Media.Color)System.Windows.Media.ColorConverter.ConvertFromString("#ffeb3b"));
                    var routeMarker = DrawRoute(Selected.Data, newPoint, walkColor);
                    Selected.Walkables.Add(new ManageableWalkable { Data = walk, Route = routeMarker });
                }
                if (_routeLocalRepository.current != null) {
                    var serviceable = new Serviceable {
                        Id = GenerateLocalId(),
                        Sequence = NextServiceableSequence(),
                        TargetNode = newPoint,
                        Distance = distance,
                        Via = viaId,
                        Route = _routeLocalRepository.current.Id.ToString()
                    };
                    Selected.Data.ServiceableRoutes.Add(serviceable);
                    var routeMarker = DrawRoute(Selected.Data, newPoint, System.Windows.Media.Brushes.Red);
                    var manageable = new ManageableServiceable { Data = serviceable, Route = routeMarker, Origin = Selected };
                    Selected.Serviceables.Add(manageable);
                    Points[Selected.Data.Id] = Selected;
                    AttachServiceableSelection(manageable);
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

                        var serviceablesToRemove = manageablePoint.Serviceables
                            .Where(s => s.Data.Id < 0)
                            .ToList();

                        foreach (var serviceable in serviceablesToRemove) {
                            if (serviceable.Route != null) {
                                _mapService.Map.Markers.Remove(serviceable.Route);
                            }
                            manageablePoint.Data.ServiceableRoutes.Remove(serviceable.Data);
                            manageablePoint.Serviceables.Remove(serviceable);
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
                            foreach (var serviceable in mp.Serviceables) {
                                if (serviceable.Route != null) _mapService.Map.Markers.Remove(serviceable.Route);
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
        List<(ManageablePoint Origin, ManageableWalkable Edge)> Walkables,
        List<(ManageablePoint Origin, ManageableServiceable Edge)> Serviceables)
            GetIncomingEdges(long targetId) {
            var incNav = new List<(ManageablePoint, ManageableNavigable)>();
            var incWalk = new List<(ManageablePoint, ManageableWalkable)>();
            var incServiceable = new List<(ManageablePoint, ManageableServiceable)>();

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
                foreach (var serviceable in mp.Serviceables) {
                    if (serviceable.Data.TargetNode.Id == targetId) {
                        incServiceable.Add((mp, serviceable));
                    }
                }
            }

            return (incNav, incWalk, incServiceable);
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
