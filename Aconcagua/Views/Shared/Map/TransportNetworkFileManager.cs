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

namespace Aconcagua.Views.Shared.Map {
    class TransportNetworkFileManager {
        private readonly MapService mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
        private readonly PointLocalManagerImpl localManager = Aconcagua.App.ServiceProvider.GetService<PointLocalManagerImpl>()!;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly PointService pointService = Aconcagua.App.ServiceProvider.GetService<PointService>()!;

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

        public async Task Import(string filePath) {
            if (!File.Exists(filePath)) return;

            await tq.RunTaskAsync("Importando red de transporte", async (p, t) => {
                string json = File.ReadAllText(filePath);
                p.Report(10);
                var tnet = JsonSerializer.Deserialize<TnetFile>(json);
                mapService.Map.Zoom = tnet?.MapConfig?.Zoom ?? mapService.Map.Zoom;
                mapService.Map.Position = new PointLatLng(tnet?.MapConfig?.Latitude ?? mapService.Map.Position.Lat, tnet?.MapConfig?.Longitude ?? mapService.Map.Position.Lng);
                p.Report(20);
                if (tnet == null || tnet.Format != "tnet") throw new Exception("Formato de archivo inválido");
                localManager.SetLastSequence(tnet.LastSequence);
                await tq.RunTaskAsync("Importando nodos", async (p1, t1) => {
                    double total = tnet.Nodes.Count;
                    double c = 0;
                    foreach (var node in tnet.Nodes) {
                        var newPoint = new Point { Id = node.Id, Latitude = node.Latitude, Longitude = node.Longitude };
                        localManager.AddOrUpdate(newPoint);
                        c++;
                        p.Report((int)Math.Round(20 + ((c/total)*40)));
                        p1.Report((int)Math.Round(100 * (c / total)));
                        await Task.Delay(1);
                    }
                });

                await tq.RunTaskAsync("Importando aristas", async (p1, t1) => {
                    double total = tnet.Edges.Count;
                    double c = 0;
                    foreach (var edge in tnet.Edges) {
                        var origin = localManager.FindPointInMemory(edge.OriginId);
                        var target = localManager.FindPointInMemory(edge.TargetId);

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

                        if (edge.Type == "navigable") {
                            if (!updatedOrigin.NavigableRoutes.Any(n => n.Id == edge.Id)) {
                                updatedOrigin.NavigableRoutes.Add(new Navigable {
                                    Id = edge.Id,
                                    TargetNode = commonTarget,
                                    Via = edge.Via,
                                    Distance = edge.Distance,
                                    Depth = edge.Depth,
                                    Capacity = edge.Capacity
                                });
                            }
                        } else if (edge.Type == "walkable") {
                            if (!updatedOrigin.WalkableRoutes.Any(w => w.Id == edge.Id)) {
                                updatedOrigin.WalkableRoutes.Add(new Walkable {
                                    Id = edge.Id,
                                    Target = commonTarget,
                                    Via = edge.Via,
                                    Distance = edge.Distance
                                });
                            }
                        } else if (edge.Type == "serviceable") {
                            if (!updatedOrigin.ServiceableRoutes.Any(s => s.Id == edge.Id)) {
                                var sequence = edge.Sequence > 0
                                    ? edge.Sequence
                                    : localManager.NextServiceableSequence();
                                localManager.SetLastSequence(sequence);
                                var via = edge.Via;
                                if (string.IsNullOrWhiteSpace(via)) {
                                    via = updatedOrigin.NavigableRoutes
                                        .FirstOrDefault(n => n.TargetNode.Id == target.Data.Id && !string.IsNullOrWhiteSpace(n.Via))
                                        ?.Via ?? string.Empty;
                                }
                                updatedOrigin.ServiceableRoutes.Add(new Serviceable {
                                    Id = edge.Id,
                                    Sequence = sequence,
                                    TargetNode = commonTarget,
                                    Via = via,
                                    Route = edge.Route,
                                    Distance = edge.Distance
                                });
                            }
                        }
                        localManager.AddOrUpdate(updatedOrigin);
                        c++;
                        p1.Report((int)Math.Round(100 * (c / total)));
                        p.Report((int)Math.Round(60 + ((c / total) * 40)));
                        await Task.Delay(1);
                    }
                });

            });
            OpenedFilePath = filePath;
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
            string json = JsonSerializer.Serialize(tnet, new JsonSerializerOptions { WriteIndented = true });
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
