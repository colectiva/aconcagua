using Aconcagua.Models.Api;
using Newtonsoft.Json;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    public class ItineraryDto {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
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

        [System.Text.Json.Serialization.JsonIgnore]
        public string PrettyPrint {
            get { return $"[{Id}] {Name}"; }
        }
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

        public static Itinerary Mapper(ItineraryDto dto) {
            return new Itinerary(dto);
        }

    }

    public class EmbeddedItineraries: IEmbedded<ItineraryDto> {
        [JsonPropertyName("itineraries")]
        public List<ItineraryDto> Items { get; set; }
    }


    public class StopoverCopyRequest {
        [JsonPropertyName("sourceItineraryId")]
        public int Source { get; set; }
        [JsonPropertyName("targetItineraryId")]
        public int Target { get; set; }
        [JsonPropertyName("referenceDistance")]
        public int ReferenceDistance { get; set; }
        [JsonPropertyName("distanceOffset")]
        public int Offset { get; set; }
        [JsonPropertyName("direction")]
        public Direction Direction { get; set; }
        public StopoverCopyRequest() { }
    }

    public class BulkTaskResponse {
        [JsonPropertyName("rowsAffected")]
        public int RowsAffected { get; set; }
    }

}
