using Aconcagua.Core.Geo;
using Aconcagua.Models.Map;
using GMap.NET;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum DockType {
        PUBLIC,
        PRIVATE,
        COMMUNITY,
        BUSINESS,
        REFERENCE
    }

    public class DockDto {
        public int Id { get; set; }
        public string Name { get; set; }
        [JsonConverter(typeof(DoubleOrStringConverter))]
        public double Latitude { get; set; }
        [JsonConverter(typeof(DoubleOrStringConverter))]
        public double Longitude { get; set; }

        [JsonConverter(typeof(DoubleOrStringConverter))]
        [JsonPropertyName("distance")]
        public double? Distance { get; set; }

        [JsonPropertyName("via")]
        public ViaDto? Via { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }
        [JsonPropertyName("type")]
        public DockType Type { get; set; }

    }

    public class Dock {

        public string BuildURI(string baseUrl) {
            return $"{baseUrl.TrimEnd('/', '\\')}/docks/${Id}";
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
        public Via? Via { get; set; }
        public Distance Distance { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }
        public DockType Type { get; set; }



        public PointLatLng Position {
            get {
                return new PointLatLng(Latitude, Longitude);
            }
        }
        public Dock() { }

        public static Dock Create(DockDto raw) {
            return new Dock {
                Id = raw.Id,
                Name = raw.Name,
                Latitude = raw.Latitude, // Culture.from(raw.Latitude),
                Longitude = raw.Longitude, // Culture.from(raw.Longitude),
                Via = new Via(raw.Via),
                Distance = new Distance(raw.Distance),
                UpdatedAt = raw.UpdatedAt,
                Type = raw.Type
            };
        }
    }

    public class DockCreationRequest {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("latitude")]
        public string Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public string Longitude { get; set; }
        [JsonPropertyName("via")]
        public string Via { get; set; }
        [JsonPropertyName("type")]
        public DockType Type { get; set; }

        public DockCreationRequest() { }
    }

    public class DockUpdateRequest {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("latitude")]
        public string Latitude { get; set; }
        [JsonPropertyName("longitude")]
        public string Longitude { get; set; }
        [JsonPropertyName("viaId")]
        public int ViaId { get; set; }
        [JsonPropertyName("type")]
        public DockType Type { get; set; }

        public DockUpdateRequest() { }
    }


    public class EmbeddedDocks {
        public List<DockDto> Docks { get; set; }
    }


}
