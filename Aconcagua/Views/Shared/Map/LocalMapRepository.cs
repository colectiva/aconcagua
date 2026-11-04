using Aconcagua.Models.Map;
using Microsoft.Data.Sqlite;
using System.IO;

namespace Aconcagua.Views.Shared.Map {
    public sealed class LocalMapRepository {
        private readonly string _connectionString;
        private readonly object _sync = new();

        public LocalMapRepository() : this(Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "Aconcagua", "map-cache.db")) {
        }

        public LocalMapRepository(string databasePath) {
            Directory.CreateDirectory(Path.GetDirectoryName(databasePath)!);
            _connectionString = new SqliteConnectionStringBuilder {
                DataSource = databasePath,
                Mode = SqliteOpenMode.ReadWriteCreate,
                Cache = SqliteCacheMode.Shared,
                Pooling = false
            }.ToString();
            Initialize();
        }

        public void Upsert(Point point) {
            lock (_sync) {
                using var connection = Open();
                using var transaction = connection.BeginTransaction();
                UpsertNode(connection, transaction, point.Id, point.Latitude, point.Longitude);

                using (var delete = connection.CreateCommand()) {
                    delete.Transaction = transaction;
                    delete.CommandText = "DELETE FROM Edges WHERE OriginId = $originId";
                    delete.Parameters.AddWithValue("$originId", point.Id);
                    delete.ExecuteNonQuery();
                }

                foreach (var edge in EnumerateEdges(point)) {
                    UpsertNode(connection, transaction, edge.Target.Id, edge.Target.Latitude, edge.Target.Longitude);
                    using var command = connection.CreateCommand();
                    command.Transaction = transaction;
                    command.CommandText = """
                        INSERT INTO Edges
                            (Id, OriginId, TargetId, Type, Sequence, Via, Route, Distance, Depth, Capacity,
                             TargetLatitude, TargetLongitude)
                        VALUES
                            ($id, $originId, $targetId, $type, $sequence, $via, $route, $distance, $depth, $capacity,
                             $targetLatitude, $targetLongitude)
                        ON CONFLICT(Id, Type) DO UPDATE SET
                            OriginId = excluded.OriginId, TargetId = excluded.TargetId,
                            Sequence = excluded.Sequence, Via = excluded.Via, Route = excluded.Route,
                            Distance = excluded.Distance, Depth = excluded.Depth, Capacity = excluded.Capacity,
                            TargetLatitude = excluded.TargetLatitude, TargetLongitude = excluded.TargetLongitude
                        """;
                    command.Parameters.AddWithValue("$id", edge.Id);
                    command.Parameters.AddWithValue("$originId", point.Id);
                    command.Parameters.AddWithValue("$targetId", edge.Target.Id);
                    command.Parameters.AddWithValue("$type", edge.Type);
                    command.Parameters.AddWithValue("$sequence", edge.Sequence);
                    command.Parameters.AddWithValue("$via", edge.Via ?? string.Empty);
                    command.Parameters.AddWithValue("$route", (object?)edge.Route ?? DBNull.Value);
                    command.Parameters.AddWithValue("$distance", edge.Distance);
                    command.Parameters.AddWithValue("$depth", edge.Depth);
                    command.Parameters.AddWithValue("$capacity", edge.Capacity);
                    command.Parameters.AddWithValue("$targetLatitude", edge.Target.Latitude);
                    command.Parameters.AddWithValue("$targetLongitude", edge.Target.Longitude);
                    command.ExecuteNonQuery();
                }

                transaction.Commit();
            }
        }

        public IReadOnlyList<Point> GetInArea(double north, double south, double west, double east) {
            lock (_sync) {
                using var connection = Open();
                using var command = connection.CreateCommand();
                command.CommandText = west <= east
                    ? "SELECT Id, Latitude, Longitude FROM Nodes WHERE Latitude BETWEEN $south AND $north AND Longitude BETWEEN $west AND $east"
                    : "SELECT Id, Latitude, Longitude FROM Nodes WHERE Latitude BETWEEN $south AND $north AND (Longitude >= $west OR Longitude <= $east)";
                command.Parameters.AddWithValue("$north", north);
                command.Parameters.AddWithValue("$south", south);
                command.Parameters.AddWithValue("$west", west);
                command.Parameters.AddWithValue("$east", east);

                var result = new List<Point>();
                var nodes = new List<(long Id, double Latitude, double Longitude)>();
                using (var reader = command.ExecuteReader()) {
                    while (reader.Read()) {
                        nodes.Add((reader.GetInt64(0), reader.GetDouble(1), reader.GetDouble(2)));
                    }
                }
                foreach (var node in nodes) {
                    result.Add(ReadPoint(connection, node.Id, node.Latitude, node.Longitude));
                }
                return result;
            }
        }

        public void DeleteNode(long id) {
            lock (_sync) {
                using var connection = Open();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Nodes WHERE Id = $id";
                command.Parameters.AddWithValue("$id", id);
                command.ExecuteNonQuery();
            }
        }

        public void DeleteEdge(long originId, long edgeId, string type) {
            lock (_sync) {
                using var connection = Open();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Edges WHERE OriginId = $originId AND Id = $id AND Type = $type";
                command.Parameters.AddWithValue("$originId", originId);
                command.Parameters.AddWithValue("$id", edgeId);
                command.Parameters.AddWithValue("$type", type);
                command.ExecuteNonQuery();
            }
        }

        public void Clear() {
            lock (_sync) {
                using var connection = Open();
                using var command = connection.CreateCommand();
                command.CommandText = "DELETE FROM Edges; DELETE FROM Nodes;";
                command.ExecuteNonQuery();
            }
        }

        private Point ReadPoint(SqliteConnection connection, long id, double latitude, double longitude) {
            var point = new Point { Id = id, Latitude = latitude, Longitude = longitude };
            using var command = connection.CreateCommand();
            command.CommandText = """
                SELECT Id, TargetId, Type, Sequence, Via, Route, Distance, Depth, Capacity,
                       TargetLatitude, TargetLongitude
                FROM Edges WHERE OriginId = $originId
                """;
            command.Parameters.AddWithValue("$originId", id);
            using var reader = command.ExecuteReader();
            while (reader.Read()) {
                var target = new CommonPoint {
                    Id = reader.GetInt64(1),
                    Latitude = reader.GetDouble(9),
                    Longitude = reader.GetDouble(10)
                };
                var type = reader.GetString(2);
                if (type == "navigable") {
                    point.NavigableRoutes.Add(new Navigable {
                        Id = reader.GetInt64(0), TargetNode = target,
                        Via = reader.GetString(4), Distance = reader.GetDouble(6), Depth = reader.GetDouble(7), Capacity = reader.GetDouble(8)
                    });
                } else if (type == "walkable") {
                    point.WalkableRoutes.Add(new Walkable {
                        Id = reader.GetInt64(0), Target = target, Via = reader.GetString(4), Distance = reader.GetDouble(6)
                    });
                } else if (type == "serviceable") {
                    point.ServiceableRoutes.Add(new Serviceable {
                        Id = reader.GetInt64(0), TargetNode = target, Sequence = reader.GetInt32(3),
                        Via = reader.GetString(4), Route = reader.IsDBNull(5) ? string.Empty : reader.GetString(5), Distance = reader.GetDouble(6)
                    });
                }
            }
            return point;
        }

        private static IEnumerable<StoredEdge> EnumerateEdges(Point point) {
            foreach (var edge in point.NavigableRoutes)
                yield return new StoredEdge(edge.Id, "navigable", edge.TargetNode, 0, edge.Via, null, edge.Distance, edge.Depth, edge.Capacity);
            foreach (var edge in point.WalkableRoutes)
                yield return new StoredEdge(edge.Id, "walkable", edge.Target, 0, edge.Via, null, edge.Distance, 0, 0);
            foreach (var edge in point.ServiceableRoutes)
                yield return new StoredEdge(edge.Id, "serviceable", edge.TargetNode, edge.Sequence, edge.Via, edge.Route, edge.Distance, 0, 0);
        }

        private static void UpsertNode(SqliteConnection connection, SqliteTransaction transaction, long id, double latitude, double longitude) {
            using var command = connection.CreateCommand();
            command.Transaction = transaction;
            command.CommandText = "INSERT INTO Nodes (Id, Latitude, Longitude) VALUES ($id, $latitude, $longitude) ON CONFLICT(Id) DO UPDATE SET Latitude = excluded.Latitude, Longitude = excluded.Longitude";
            command.Parameters.AddWithValue("$id", id);
            command.Parameters.AddWithValue("$latitude", latitude);
            command.Parameters.AddWithValue("$longitude", longitude);
            command.ExecuteNonQuery();
        }

        private SqliteConnection Open() {
            var connection = new SqliteConnection(_connectionString);
            connection.Open();
            return connection;
        }

        private void Initialize() {
            lock (_sync) {
                using var connection = Open();
                using var command = connection.CreateCommand();
                command.CommandText = """
                    PRAGMA foreign_keys = ON;
                    CREATE TABLE IF NOT EXISTS Nodes (
                        Id INTEGER PRIMARY KEY,
                        Latitude REAL NOT NULL,
                        Longitude REAL NOT NULL
                    );
                    CREATE TABLE IF NOT EXISTS Edges (
                        Id INTEGER NOT NULL,
                        OriginId INTEGER NOT NULL,
                        TargetId INTEGER NOT NULL,
                        Type TEXT NOT NULL,
                        Sequence INTEGER NOT NULL,
                        Via TEXT NOT NULL,
                        Route TEXT NULL,
                        Distance REAL NOT NULL,
                        Depth REAL NOT NULL,
                        Capacity REAL NOT NULL,
                        TargetLatitude REAL NOT NULL,
                        TargetLongitude REAL NOT NULL,
                        PRIMARY KEY (Id, Type),
                        FOREIGN KEY (OriginId) REFERENCES Nodes(Id) ON DELETE CASCADE
                    );
                    CREATE INDEX IF NOT EXISTS IX_Nodes_Location ON Nodes(Latitude, Longitude);
                    CREATE INDEX IF NOT EXISTS IX_Edges_Origin ON Edges(OriginId);
                    """;
                command.ExecuteNonQuery();
            }
        }

        private sealed record StoredEdge(long Id, string Type, CommonPoint Target, int Sequence, string Via, string? Route, double Distance, double Depth, double Capacity);
    }
}
