using Aconcagua.Models.Map;
using Aconcagua.Views.Shared.Map.Impl;
using System.Runtime.CompilerServices;
using Xunit;

namespace Aconcagua.Tests;

public class PointLocalManagerTests {
    [Fact]
    public void SetLastSequence_NeverMovesSequenceBackwards() {
        var manager = CreateManager();

        manager.SetLastSequence(10);
        manager.SetLastSequence(4);

        Assert.Equal(10, manager.LastSequence);
    }

    [Fact]
    public void NextServiceableSequence_IncrementsLastSequence() {
        var manager = CreateManager();
        manager.SetLastSequence(21);

        var first = manager.NextServiceableSequence();
        var second = manager.NextServiceableSequence();

        Assert.Equal(22, first);
        Assert.Equal(23, second);
        Assert.Equal(23, manager.LastSequence);
    }

    [Fact]
    public void NeedsUpdate_ReturnsFalseWhenPointDataIsUnchanged() {
        var manager = CreateManager();
        var stored = CreatePoint(1, 2);
        var current = CreatePoint(1, 2);

        Assert.False(manager.NeedsUpdate(current, stored));
    }

    [Fact]
    public void NeedsUpdate_ReturnsTrueWhenCoordinatesChange() {
        var manager = CreateManager();
        var stored = CreatePoint(1, 2);
        var current = CreatePoint(1.1, 2);

        Assert.True(manager.NeedsUpdate(current, stored));
    }

    [Fact]
    public void NeedsUpdate_ReturnsTrueWhenAConnectionIsAdded() {
        var manager = CreateManager();
        var stored = CreatePoint(1, 2);
        var current = CreatePoint(1, 2);
        current.WalkableRoutes.Add(new Walkable {
            Id = -1,
            Target = new CommonPoint { Id = 2, Latitude = 1, Longitude = 2 }
        });

        Assert.True(manager.NeedsUpdate(current, stored));
    }

    [Fact]
    public void FindPointInMemory_ReturnsPointById() {
        var manager = CreateManager();
        var point = new ManageablePoint { Data = CreatePoint(-1, 2) };
        manager.Points[point.Data.Id] = point;

        Assert.Same(point, manager.FindPointInMemory(-1));
        Assert.Null(manager.FindPointInMemory(-2));
    }

    private static PointLocalManagerImpl CreateManager() {
        var manager = (PointLocalManagerImpl)RuntimeHelpers.GetUninitializedObject(typeof(PointLocalManagerImpl));
        manager.Points = new Dictionary<long, ManageablePoint>();
        return manager;
    }

    private static Point CreatePoint(double latitude, double longitude) => new() {
        Id = -1,
        Latitude = latitude,
        Longitude = longitude
    };
}
