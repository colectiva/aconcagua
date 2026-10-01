using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    /**
     *         {
            "id": 2,
            "distance": "900",
            "created_at": "2026-08-15T12:36:17.000000Z",
            "updated_at": "2026-08-15T12:36:17.000000Z",
            "order": 1,
            "itinerary_id": 1,
            "dock_id": 2,
            "dock": {
                "id": 2,
                "name": "La Perla",
                "latitude": "-34.382466",
                "longitude": "-58.559731",
                "created_at": "2026-08-09T18:46:26.000000Z",
                "updated_at": "2026-08-09T18:46:26.000000Z",
                "deleted_at": null
            },
            "start": {
                "id": 2,
                "name": "La Perla",
                "latitude": "-34.382466",
                "longitude": "-58.559731",
                "created_at": "2026-08-09T18:46:26.000000Z",
                "updated_at": "2026-08-09T18:46:26.000000Z"
            },
            "end": {
                "id": 2,
                "name": "La Perla",
                "latitude": "-34.382466",
                "longitude": "-58.559731",
                "created_at": "2026-08-09T18:46:26.000000Z",
                "updated_at": "2026-08-09T18:46:26.000000Z"
            }
        }, */
    public class StopoverDto {
        public int Id { get; set; }
        [JsonConverter(typeof(DoubleOrStringConverter))]
        public double Distance { get; set; }
        [JsonIgnore]
        public int ItineraryId { get; set; }
        [JsonPropertyName("itinerary")]
        public ItineraryDto Itinerary { get; set; }
        [JsonIgnore]
        public int DockId { get; set; }
        [JsonPropertyName("dock")]
        public DockDto Dock { get; set; }

        public StopoverDto() { }
    }

    public class Stopover {
        public int Id { get; set; }
        public TimeSpan Distance { get; set; }
        public Itinerary Itinerary { get; set; }
        public Dock Dock { get; set; }

        public Stopover() { }

        public Stopover(StopoverDto dto) {
            Id = dto.Id;
            Distance = TimeSpan.FromSeconds(dto.Distance);
            Itinerary = new Itinerary(dto.Itinerary);
            Dock = Dock.Create(dto.Dock);
        }

        public static Stopover Mapper(StopoverDto dto) {
            return new Stopover(dto);
        }

    }

    public class EmbeddedStopovers: IEmbedded<StopoverDto> {
        [JsonPropertyName("stopovers")] 
        public List<StopoverDto> Items { get; set; }
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum Direction {
        FROM,
        TO
    }
    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum StopoverCopyAction {
        ADD,
        SUBSTRACT
    }

}
