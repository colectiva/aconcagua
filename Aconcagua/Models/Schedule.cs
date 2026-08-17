using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models {
    public class ScheduleDto {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("time")]
        public TimeOnly Time { get; set; }
        [JsonPropertyName("created_at")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("updated_at")]
        public DateTime UpdatedAt { get; set; }
        [JsonPropertyName("route_id")]
        public int RouteId { get; set; }
        [JsonPropertyName("dock_id")]
        public int DockId { get; set; }

        public ScheduleDto() { }
    }
}
