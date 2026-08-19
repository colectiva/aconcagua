using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models {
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
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        [JsonPropertyName("itinerary_id")]
        public int ItineraryId { get; set; }
        [JsonPropertyName("itinerary")]
        public ItineraryDto Itinerary { get; set; }
        [JsonPropertyName("dock_id")]
        public int DockId { get; set; }
        [JsonPropertyName("dock")]
        public DockDto Dock { get; set; }

        public StopoverDto() { }
    }

    public class Stopover {
        public int Id { get; set; }
        public TimeSpan Distance { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int Order { get; set; }
        public int ItineraryId { get; set; }
        public int DockId { get; set; }
        public ItineraryDto Itinerary { get; set; }
        public Models.Dock Dock { get; set; }

        public Stopover() { }

        public Stopover(StopoverDto dto) {
            Id = dto.Id;
            Distance = TimeSpan.FromSeconds(dto.Distance);
            CreatedAt = dto.CreatedAt;
            UpdatedAt = dto.UpdatedAt;
            ItineraryId = dto.ItineraryId;
            Itinerary = dto.Itinerary;
            DockId = dto.DockId;
            Dock = Models.Dock.Create(dto.Dock);
        }
    }

}
