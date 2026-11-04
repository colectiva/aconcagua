using Aconcagua.Models.Map;
using Aconcagua.Views.Shared.Map;
using Xunit;

namespace Aconcagua.Tests;

public sealed class LocalMapRepositoryTests {
    [Fact]
    public void UpsertAndGetInArea_ReconstructsEdgesAndKeepsOutsideNodesOutOfQuery() {
        var path = Path.Combine(Path.GetTempPath(), $"aconcagua-map-{Guid.NewGuid():N}.db");
        try {
            var repository = new LocalMapRepository(path);
            repository.Upsert(new Point {
                Id = 1,
                Latitude = 10,
                Longitude = 10,
                NavigableRoutes = {
                    new Navigable {
                        Id = 20,
                        TargetNode = new CommonPoint { Id = 2, Latitude = 20, Longitude = 20 },
                        Via = "3",
                        Distance = 100,
                        Depth = 50,
                        Capacity = 2
                    }
                }
            });

            var visible = repository.GetInArea(11, 9, 9, 11);

            var point = Assert.Single(visible);
            var edge = Assert.Single(point.NavigableRoutes);
            Assert.Equal(1, point.Id);
            Assert.Equal(2, edge.TargetNode.Id);
            Assert.Equal(20, edge.TargetNode.Latitude);
        } finally {
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists($"{path}-shm")) File.Delete($"{path}-shm");
            if (File.Exists($"{path}-wal")) File.Delete($"{path}-wal");
        }
    }

    [Fact]
    public void DeleteNode_RemovesItsEdges() {
        var path = Path.Combine(Path.GetTempPath(), $"aconcagua-map-{Guid.NewGuid():N}.db");
        try {
            var repository = new LocalMapRepository(path);
            repository.Upsert(new Point {
                Id = 1,
                Latitude = 10,
                Longitude = 10,
                WalkableRoutes = {
                    new Walkable { Id = 30, Target = new CommonPoint { Id = 2, Latitude = 10, Longitude = 11 } }
                }
            });

            repository.DeleteNode(1);

            var remaining = repository.GetInArea(90, -90, -180, 180);
            Assert.DoesNotContain(remaining, point => point.Id == 1);
            Assert.DoesNotContain(remaining.SelectMany(point => point.WalkableRoutes), edge => edge.Id == 30);
        } finally {
            if (File.Exists(path)) File.Delete(path);
            if (File.Exists($"{path}-shm")) File.Delete($"{path}-shm");
            if (File.Exists($"{path}-wal")) File.Delete($"{path}-wal");
        }
    }
}
