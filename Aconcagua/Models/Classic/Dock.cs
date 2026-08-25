using Aconcagua.Core.Geo;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace Aconcagua.Models.Classic {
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
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }

    }

    public class Dock {

        public string BuildURI(string baseUrl) {
            return $"{baseUrl.TrimEnd('/', '\\')}/docks/${Id}";
        }

        public int Id { get; set; }
        public string Name { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }

        public Distance Distance { get; set; }

        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }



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
                Distance = new Distance(raw.Distance),
                UpdatedAt = raw.UpdatedAt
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

        public DockCreationRequest() { }
    }


    public class EmbeddedDocks {
        public List<DockDto> Docks { get; set; }
    }


}
