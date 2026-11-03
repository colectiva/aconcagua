using GMap.NET;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Map {

    public class EdgeDistanceUpdateRequest {
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
    }


    public class Serviceable {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("sequence")]
        public int Sequence { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        public CommonPoint TargetNode { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("route")]
        public string Route { get; set; }
        public Serviceable() { }
    }

    public class Navigable {
        [JsonPropertyName("depth")]
        public double Depth { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("id")]
        public long Id { get; set; }
        public CommonPoint TargetNode { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("capacity")]
        public double Capacity { get; set; }
        public Navigable() { }

    }

    public class Walkable {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("target")]
        public CommonPoint Target { get; set; }
        public Walkable() { }

    }

    public class CommonPoint {
        [JsonPropertyName("id")]
        public long Id { get; set; }
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public PointLatLng Position { get {  return new PointLatLng(Latitude, Longitude); } }
        public CommonPoint() { }
    }

    public class Point : CommonPoint {
        [JsonPropertyName("navigableRoutes")]
        public List<Navigable> NavigableRoutes { get; set; } = new List<Navigable>();
        [JsonPropertyName("walkableRoutes")]
        public List<Walkable> WalkableRoutes { get; set; } = new List<Walkable>();
        [JsonPropertyName("serviceableRoutes")]
        public List<Serviceable> ServiceableRoutes { get; set; } = new List<Serviceable>();
        public Point() : base() { }
    }

    public class PointCreationRequest {
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public PointCreationRequest() { }
    }

    public class PointUpdateRequest {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        public PointUpdateRequest() { }
    }

    public class NavigableConnectionRequest {
        [JsonPropertyName("targetId")]
        public long TargetId { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("depth")]
        public double Depth { get; set; }
        [JsonPropertyName("capacity")]
        public int Capacity { get; set; }

        public NavigableConnectionRequest() { }
    }

    public class WalkableConnectionRequest {
        [JsonPropertyName("targetId")]
        public long TargetId { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }

        public WalkableConnectionRequest() { }
    }

    public class NavigablePointRequest {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("depth")]
        public double Depth { get; set; }

        [JsonPropertyName("capacity")]
        public int Capacity { get; set; }

        public NavigablePointRequest() { }
    }

    public class WalkablePointResponse {
        [JsonPropertyName("origin")]
        public Point Origin { get; set; }
        [JsonPropertyName("target")]
        public Point Target { get; set; }
        public WalkablePointResponse() { }
    }

    public class WalkablePointRequest {
        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }

        public WalkablePointRequest() { }
    }

    public class NavigablePointResponse {
        [JsonPropertyName("origin")]
        public Point Origin { get; set; }
        [JsonPropertyName("target")]
        public Point Target { get; set; }
        public NavigablePointResponse() { }
    }


    public class ServiceableRouteRequest {
        [JsonPropertyName("targetId")]
        public long TargetId { get; set; }
        [JsonPropertyName("sequence")]
        public int Sequence { get; set; }
        [JsonPropertyName("distance")]
        public double Distance { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("route")]
        public string Route { get; set; }
        public ServiceableRouteRequest() { }
    }


}
