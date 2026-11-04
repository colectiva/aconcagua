using Aconcagua.Models.Map;
using Aconcagua.Views.Shared.Map;
using System.Text.Json;
using System.Text.Json.Serialization;
using Xunit;

namespace Aconcagua.Tests;

public class TransportNetworkFileManagerTests {
    [Fact]
    public void BuildImportedServiceableSequences_NormalUsesAscendingSourceSequence() {
        var edges = CreateServiceableEdges();

        var result = TransportNetworkFileManager.BuildImportedServiceableSequences(edges, 21, invertSequences: false);

        Assert.Equal(22, result[-1]);
        Assert.Equal(23, result[-2]);
        Assert.Equal(24, result[-3]);
        Assert.Equal(25, result[-4]);
    }

    [Fact]
    public void BuildImportedServiceableSequences_InvertedUsesDescendingSourceSequence() {
        var edges = CreateServiceableEdges();

        var result = TransportNetworkFileManager.BuildImportedServiceableSequences(edges, 21, invertSequences: true);

        Assert.Equal(25, result[-1]);
        Assert.Equal(24, result[-2]);
        Assert.Equal(23, result[-3]);
        Assert.Equal(22, result[-4]);
    }

    [Fact]
    public void BuildImportedServiceableSequences_IgnoresNonServiceableEdges() {
        var edges = CreateServiceableEdges();
        edges.Add(new TnetEdge { Id = -99, Type = "navigable", Sequence = 1 });

        var result = TransportNetworkFileManager.BuildImportedServiceableSequences(edges, 5, invertSequences: false);

        Assert.Equal(4, result.Count);
        Assert.DoesNotContain(-99, result.Keys);
    }

    [Fact]
    public void BuildImportedServiceableSequences_StartsAfterCurrentLastSequence() {
        var result = TransportNetworkFileManager.BuildImportedServiceableSequences(
            [new TnetEdge { Id = -1, Type = "serviceable", Sequence = 1 }],
            100,
            invertSequences: false);

        Assert.Equal(101, result[-1]);
    }

    [Fact]
    public void TnetFile_SerializesRouteIdAtRoot() {
        var tnet = new TnetFile {
            RouteId = "14",
            Edges = [new TnetEdge { Id = -1, Type = "serviceable", Route = null }]
        };

        var json = JsonSerializer.Serialize(tnet, new JsonSerializerOptions {
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
        });
        using var document = JsonDocument.Parse(json);

        Assert.Equal("14", document.RootElement.GetProperty("routeId").GetString());
        Assert.DoesNotContain("\"route\"", json);
    }

    [Fact]
    public void GenerateSignature_ReturnsGuidString() {
        var manager = (TransportNetworkFileManager)System.Runtime.CompilerServices.RuntimeHelpers
            .GetUninitializedObject(typeof(TransportNetworkFileManager));

        Assert.True(Guid.TryParse(manager.generateSignature(), out _));
    }

    private static List<TnetEdge> CreateServiceableEdges() =>
    [
        new TnetEdge { Id = -1, Type = "serviceable", Sequence = 1 },
        new TnetEdge { Id = -2, Type = "serviceable", Sequence = 2 },
        new TnetEdge { Id = -3, Type = "serviceable", Sequence = 3 },
        new TnetEdge { Id = -4, Type = "serviceable", Sequence = 4 }
    ];
}
