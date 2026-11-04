using Aconcagua.Models.Classic.Hydrology;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    public class RouteConditionDto {
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("deletedAt")]
        public DateTime? DeletedAt { get; set; }
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("maxLevel")]
        public double MaxLevel { get; set; }
        [JsonPropertyName("minLevel")]
        public double MinLevel { get; set; }
        [JsonPropertyName("route")]
        public RouteDto Route { get; set; }
        [JsonPropertyName("station")]
        public NetworkStation Station { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
        public RouteConditionDto() { }
    }
    public class RouteCondition {
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("deletedAt")]
        public DateTime? DeletedAt { get; set; }
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("maxLevel")]
        public double MaxLevel { get; set; }
        [JsonPropertyName("minLevel")]
        public double MinLevel { get; set; }
        [JsonPropertyName("route")]
        public Route Route { get; set; }
        [JsonPropertyName("station")]
        public NetworkStation Station { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
        [JsonIgnore]
        public string DisplayText => $"{MinLevel:0.##}-{MaxLevel:0.##} mts en {Station?.Name ?? "estación desconocida"}";
        public RouteCondition() { }
        public RouteCondition(RouteConditionDto dto) : this() {
            this.CreatedAt = dto.CreatedAt;
            this.DeletedAt = dto.DeletedAt;
            this.Id = dto.Id;
            this.MaxLevel = dto.MaxLevel;
            this.MinLevel = dto.MinLevel;
            if(dto.Route != null) this.Route = new Route(dto.Route);
            this.Station = dto.Station;
            this.UpdatedAt = dto.UpdatedAt;
        }
        public static RouteCondition Mapper(RouteConditionDto dto) {
            return new RouteCondition(dto);
        }
    }

    public class EmbeddedRouteCondition {
        [JsonPropertyName("routeConditions")]
        public List<RouteConditionDto> RouteConditions { get; set; }
    }

    public class RouteConditionCreationRequest {
        public double MaxLevel { get; set; }
        [JsonPropertyName("minLevel")]
        public double MinLevel { get; set; }
        [JsonPropertyName("route")]
        public int RouteId { get; set; }
        [JsonPropertyName("station")]
        public int StationId { get; set; }

    }


}
