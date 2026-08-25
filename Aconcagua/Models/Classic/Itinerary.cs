using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    public class ItineraryDto {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [JsonIgnore]
        public int DockId { get; set; }
        [JsonPropertyName("dock")]
        public DockDto Dock { get; set; }

        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime UpdatedAt { get; set; }

        public ItineraryDto() { }

    }

    public class Itinerary {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public Dock Dock { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }

        public Itinerary() {
        }
        public Itinerary(ItineraryDto dto) {
            this.Id = dto.Id;
            this.Name = dto.Name;
            this.Description = dto.Description;
            if(dto.Dock != null) this.Dock = Dock.Create(dto.Dock);
            this.CreatedAt = dto.CreatedAt;
            this.UpdatedAt = dto.UpdatedAt;
        }


    }

    public class EmbeddedItineraries {
        public List<ItineraryDto> Itineraries { get; set; }
    }

}
