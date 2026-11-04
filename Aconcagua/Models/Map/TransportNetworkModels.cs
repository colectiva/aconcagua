using System.Text.Json.Serialization;

namespace Aconcagua.Models.Map {

    public class TnetMapConfig {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        [JsonPropertyName("zoom")]
        public double Zoom { get; set; } = 15;
    }
    public class TnetFile {
        [JsonPropertyName("format")]
        public string Format { get; set; } = "tnet";
        [JsonPropertyName("name")]
        public string Name { get; set; } = string.Empty;
        [JsonPropertyName("routeId")]
        public string RouteId { get; set; } = string.Empty;
        [JsonPropertyName("signature")]
        public string Signature { get; set; } = string.Empty;
        [JsonPropertyName("lastSequence")]
        public int LastSequence { get; set; }
        [JsonPropertyName("nodes")]
        public List<TnetNode> Nodes { get; set; } = new();
        [JsonPropertyName("edges")]
        public List<TnetEdge> Edges { get; set; } = new();
        [JsonPropertyName("config")]
        public TnetMapConfig MapConfig { get; set; } = new();
    }

    public class TnetNode {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("lat")]
        public double Latitude { get; set; }
        [JsonPropertyName("lng")]
        public double Longitude { get; set; }
    }

    public class TnetEdge {
        [JsonPropertyName("id")] 
        public long Id { get; set; }
        [JsonPropertyName("sequence")]
        public int Sequence { get; set; }
        [JsonPropertyName("originId")] 
        public long OriginId { get; set; }
        [JsonPropertyName("targetId")] 
        public long TargetId { get; set; }
        [JsonPropertyName("type")] 
        public string Type { get; set; } = string.Empty;
        [JsonPropertyName("via")] 
        public string Via { get; set; } = string.Empty;
        [JsonPropertyName("route")]
        public string? Route { get; set; }
        [JsonPropertyName("distance")] 
        public double Distance { get; set; }
        [JsonPropertyName("depth")] 
        public double Depth { get; set; }
        [JsonPropertyName("capacity")] 
        public double Capacity { get; set; }
    }
}
