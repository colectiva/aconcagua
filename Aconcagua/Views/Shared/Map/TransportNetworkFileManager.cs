using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Aconcagua.Views.Shared.Map.Impl;
using Aconcagua.Views.Shared.Map.Windows;
using GMap.NET;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.IO;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Views.Shared.Map {
    class TransportNetworkFileManager {
        private readonly MapService mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
        private readonly PointLocalManagerImpl localManager = Aconcagua.App.ServiceProvider.GetService<PointLocalManagerImpl>()!;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly PointService pointService = Aconcagua.App.ServiceProvider.GetService<PointService>()!;
        private readonly RouteLocalRepository routeLocalRepository = Aconcagua.App.ServiceProvider.GetService<RouteLocalRepository>()!;

        private string _path = string.Empty;
        public string OpenedFilePath {
            get { return _path; }
            set { 
                _path = value;
                FileOpened?.Invoke(this, _path);
            }
        }

        public event EventHandler<string>? FileOpened;


        public TransportNetworkFileManager() {
            Aconcagua.App.OnFileOpened += async (s, path) => {
                await LoadStartupFile();
            };
        }

        private async Task LoadStartupFile() {
            if (!string.IsNullOrEmpty(Aconcagua.App.StartupFilePath)) {
                await Import(Aconcagua.App.StartupFilePath);
            }
        }

        public string generateSignature() {
            return Guid.NewGuid().ToString();
        }

        internal static Dictionary<long, int> BuildImportedServiceableSequences(
            IEnumerable<TnetEdge> edges,
            int lastSequence,
            bool invertSequences) {
            var orderedEdges = edges
                .Where(e => e.Type == "serviceable")
                .OrderBy(e => e.Sequence, invertSequences
                    ? Comparer<int>.Create((x, y) => y.CompareTo(x))
                    : Comparer<int>.Default);

            return orderedEdges
                .Select((edge, index) => new { edge.Id, Sequence = lastSequence + index + 1 })
                .ToDictionary(x => x.Id, x => x.Sequence);
        }

        public async Task Import(string filePath) {
            if (!File.Exists(filePath)) return;

            var tnet = JsonSerializer.Deserialize<TnetFile>(File.ReadAllText(filePath));
            if (tnet == null || tnet.Format != "tnet") throw new Exception("Formato de archivo inválido");
            await SelectRouteIfNeeded(tnet.RouteId);

            await tq.RunTaskAsync("Importando red de transporte", async (p, t) => {
                p.Report(10);
                mapService.Map.Zoom = tnet.MapConfig?.Zoom ?? mapService.Map.Zoom;
                mapService.Map.Position = new PointLatLng(tnet.MapConfig?.Latitude ?? mapService.Map.Position.Lat, tnet.MapConfig?.Longitude ?? mapService.Map.Position.Lng);
                p.Report(20);
                localManager.SetLastSequence(tnet.LastSequence);
                await ImportContents(tnet, false, false, p);
            });
            OpenedFilePath = filePath;
        }

        private async Task SelectRouteIfNeeded(string routeId) {
            if (!int.TryParse(routeId, out var parsedRouteId)
                || routeLocalRepository.current?.Id == parsedRouteId) {
                return;
            }

            localManager.SuspendRouteSynchronization = true;
            try {
                await routeLocalRepository.LoadRoute(parsedRouteId);
            } finally {
                localManager.SuspendRouteSynchronization = false;
            }
        }

        public async Task Append(string filePath, bool invertSequences = false) {
            if (!File.Exists(filePath)) return;

            await tq.RunTaskAsync("Adjuntando red de transporte", async (p, t) => {
                string json = File.ReadAllText(filePath);
                var tnet = JsonSerializer.Deserialize<TnetFile>(json);
                if (tnet == null || tnet.Format != "tnet") throw new Exception("Formato de archivo inválido");
                await ImportContents(tnet, true, invertSequences, p);
            });
        }

        private async Task ImportContents(TnetFile tnet, bool append, bool invertSequences, IProgress<int> progress) {
                var routeId = append && routeLocalRepository.current != null
                    ? routeLocalRepository.current.Id.ToString()
                    : tnet.RouteId;
                var importedServiceableSequences = append
                    ? BuildImportedServiceableSequences(tnet.Edges, localManager.LastSequence, invertSequences)
                    : new Dictionary<long, int>();
                var importedNodeIds = new Dictionary<long, long>();
                var importedEdgeIds = localManager.Points.Values
                    .SelectMany(x => x.Data.NavigableRoutes.Select(n => n.Id)
                        .Concat(x.Data.WalkableRoutes.Select(w => w.Id))
                        .Concat(x.Data.ServiceableRoutes.Select(s => s.Id)))
                    .ToHashSet();
                var nextNodeId = localManager.Points.Keys.Where(x => x < 0).DefaultIfEmpty(0).Min() - 1;
                var nextEdgeId = localManager.Points.Values
                    .SelectMany(x => x.Data.NavigableRoutes.Select(n => n.Id)
                        .Concat(x.Data.WalkableRoutes.Select(w => w.Id))
                        .Concat(x.Data.ServiceableRoutes.Select(s => s.Id)))
                    .Where(x => x < 0).DefaultIfEmpty(0).Min() - 1;

                await tq.RunTaskAsync("Importando nodos", async (p1, t1) => {
                    double total = tnet.Nodes.Count;
                    double c = 0;
                    foreach (var node in tnet.Nodes) {
                        var nodeId = node.Id;
                        if (append || localManager.FindPointInMemory(nodeId) != null) {
                            nodeId = nextNodeId--;
                        }
                        importedNodeIds[node.Id] = nodeId;
                        var newPoint = new Point { Id = nodeId, Latitude = node.Latitude, Longitude = node.Longitude };
                        localManager.AddOrUpdate(newPoint);
                        c++;
                        progress.Report((int)Math.Round(20 + ((c / total) * 40)));
                        p1.Report((int)Math.Round(100 * (c / total)));
                        await Task.Delay(1);
                    }
                });

                await tq.RunTaskAsync("Importando aristas", async (p1, t1) => {
                    double total = tnet.Edges.Count;
                    double c = 0;
                    foreach (var edge in tnet.Edges) {
                        var invertServiceable = invertSequences && edge.Type == "serviceable";
                        var sourceId = invertServiceable ? edge.TargetId : edge.OriginId;
                        var destinationId = invertServiceable ? edge.OriginId : edge.TargetId;
                        var originId = importedNodeIds.GetValueOrDefault(sourceId, sourceId);
                        var targetId = importedNodeIds.GetValueOrDefault(destinationId, destinationId);
                        var origin = localManager.FindPointInMemory(originId);
                        var target = localManager.FindPointInMemory(targetId);

                        if (origin == null || target == null) continue;

                        var updatedOrigin = new Point {
                            Id = origin.Data.Id,
                            Latitude = origin.Data.Latitude,
                            Longitude = origin.Data.Longitude,
                            NavigableRoutes = origin.Data.NavigableRoutes.ToList(),
                             WalkableRoutes = origin.Data.WalkableRoutes.ToList(),
                             ServiceableRoutes = origin.Data.ServiceableRoutes.ToList()
                        };

                        var commonTarget = new CommonPoint { Id = target.Data.Id, Latitude = target.Data.Latitude, Longitude = target.Data.Longitude };

                        var edgeId = append || importedEdgeIds.Contains(edge.Id)
                            ? nextEdgeId--
                            : edge.Id;
                        importedEdgeIds.Add(edgeId);

                        if (edge.Type == "navigable") {
                            if (!updatedOrigin.NavigableRoutes.Any(n => n.Id == edgeId)) {
                                updatedOrigin.NavigableRoutes.Add(new Navigable {
                                    Id = edgeId,
                                    TargetNode = commonTarget,
                                    Via = edge.Via,
                                    Distance = edge.Distance,
                                    Depth = edge.Depth,
                                    Capacity = edge.Capacity
                                });
                            }
                        } else if (edge.Type == "walkable") {
                            if (!updatedOrigin.WalkableRoutes.Any(w => w.Id == edgeId)) {
                                updatedOrigin.WalkableRoutes.Add(new Walkable {
                                    Id = edgeId,
                                    Target = commonTarget,
                                    Via = edge.Via,
                                    Distance = edge.Distance
                                });
                            }
                        } else if (edge.Type == "serviceable") {
                            if (!updatedOrigin.ServiceableRoutes.Any(s => s.Id == edgeId)) {
                                var sequence = append && importedServiceableSequences.TryGetValue(edge.Id, out var importedSequence)
                                    ? importedSequence
                                    : edge.Sequence;
                                if (sequence <= 0) sequence = localManager.NextServiceableSequence();
                                localManager.SetLastSequence(sequence);
                                var via = edge.Via;
                                if (string.IsNullOrWhiteSpace(via)) {
                                    via = updatedOrigin.NavigableRoutes
                                        .FirstOrDefault(n => n.TargetNode.Id == target.Data.Id && !string.IsNullOrWhiteSpace(n.Via))
                                        ?.Via ?? string.Empty;
                                }
                                updatedOrigin.ServiceableRoutes.Add(new Serviceable {
                                    Id = edgeId,
                                    Sequence = sequence,
                                    TargetNode = commonTarget,
                                    Via = via,
                                    Route = string.IsNullOrWhiteSpace(routeId) ? edge.Route ?? string.Empty : routeId,
                                    Distance = edge.Distance
                                });
                            }
                        }
                        localManager.AddOrUpdate(updatedOrigin);
                        c++;
                        p1.Report((int)Math.Round(100 * (c / total)));
                        progress.Report((int)Math.Round(60 + ((c / total) * 40)));
                        await Task.Delay(1);
                    }
                });

        }

        public TnetFile Build(string filePath, string projectName) {
            var config = new TnetMapConfig {
                Latitude = mapService.Map.Position.Lat,
                Longitude = mapService.Map.Position.Lng,
                Zoom = mapService.Map.Zoom
            };

            var signature = "";
            var previousLastSequence = 0;
            if (filePath == OpenedFilePath) {
                string jj = File.ReadAllText(filePath);
                var tt = JsonSerializer.Deserialize<TnetFile>(jj);
                if (tt != null) {
                    signature = tt.Signature;
                    previousLastSequence = tt.LastSequence;
                } else {
                    signature = generateSignature();
                }
            } else {
                signature = generateSignature();
            }

            var tnet = new TnetFile {
                Name = projectName,
                RouteId = routeLocalRepository.current?.Id.ToString() ?? string.Empty,
                MapConfig = config,
                Signature = signature,
                LastSequence = Math.Max(localManager.LastSequence, previousLastSequence)
            };
            foreach (var mp in localManager.Points.Values) {
                if (mp.Data.Id < 0) {
                    tnet.Nodes.Add(new TnetNode {
                        Id = mp.Data.Id,
                        Latitude = mp.Data.Latitude,
                        Longitude = mp.Data.Longitude
                    });
                }
                foreach (var nav in mp.Data.NavigableRoutes.Where(n => n.Id < 0)) {
                    tnet.Edges.Add(new TnetEdge {
                        Id = nav.Id,
                        OriginId = mp.Data.Id,
                        TargetId = nav.TargetNode.Id,
                        Type = "navigable",
                        Via = nav.Via,
                        Distance = nav.Distance,
                        Depth = nav.Depth,
                        Capacity = nav.Capacity
                    });
                }
                foreach (var walk in mp.Data.WalkableRoutes.Where(w => w.Id < 0)) {
                    tnet.Edges.Add(new TnetEdge {
                        Id = walk.Id,
                        OriginId = mp.Data.Id,
                        TargetId = walk.Target.Id,
                        Type = "walkable",
                        Via = walk.Via,
                        Distance = walk.Distance
                    });
                }
                foreach (var manageableServiceable in mp.Serviceables.Where(s => s.Data.Id < 0)) {
                    var serviceable = manageableServiceable.Data;
                    if (serviceable.Sequence <= 0) {
                        serviceable.Sequence = localManager.NextServiceableSequence();
                    }
                    tnet.LastSequence = Math.Max(tnet.LastSequence, serviceable.Sequence);
                    var via = serviceable.Via;
                    if (string.IsNullOrWhiteSpace(via)) {
                        via = mp.Data.NavigableRoutes
                            .FirstOrDefault(n => n.TargetNode.Id == serviceable.TargetNode.Id && !string.IsNullOrWhiteSpace(n.Via))
                            ?.Via ?? string.Empty;
                    }
                    tnet.Edges.Add(new TnetEdge {
                        Id = serviceable.Id,
                        Sequence = serviceable.Sequence,
                        OriginId = mp.Data.Id,
                        TargetId = serviceable.TargetNode.Id,
                        Type = "serviceable",
                        Via = via,
                        Route = serviceable.Route,
                        Distance = serviceable.Distance
                    });
                }
            }
            return tnet;
        }

        public async Task Export(string filePath, string projectName) {
            var tnet = this.Build(filePath, projectName);
            string json = JsonSerializer.Serialize(tnet, new JsonSerializerOptions {
                WriteIndented = true,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            });
            File.WriteAllText(filePath, json);
            OpenedFilePath = filePath;
        }

        public async Task Export(string projectName) {
            if (string.IsNullOrEmpty(OpenedFilePath)) {
                throw new InvalidOperationException("No file has been opened for export.");
            }
            await Export(OpenedFilePath, projectName);
        }

        public void Close() {
            localManager.Clear();
            OpenedFilePath = string.Empty;
        }

        public async Task Commit() {
            await this.Export("");
            var window = new CommitTransportNetworkFileChangesWindow() {
                Owner = System.Windows.Application.Current.MainWindow
            };
            if (window.ShowDialog() == true) {
                var file = this.Build(this.OpenedFilePath, "");
                await tq.RunTaskAsync("Consolidando cambios en la red de transporte", async (p, t) => {
                    await pointService
                        .BulkLoad(file)
                        .WithCancellation(t)
                        .ReportProgress(p)
                        .Ok(async (list) => {
                            await localManager.ClearLocalData();
                            await tq.RunTaskAsync("Renderizando nodos nuevos", async (p1, t1) => {
                                double total = list.Count;
                                double c = 0;
                                list.ForEach(async x => {
                                    localManager.AddOrUpdate(x);
                                    c++;
                                    p1.Report((int)Math.Round(100 * (c / total)));
                                    await Task.Delay(1);
                                });
                            });
                        })
                        .RunAsync();
                });
            }
        }



    }
}
