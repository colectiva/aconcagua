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
        [JsonPropertyName("route")]
        public RouteDto? Route { get; set; }
        [JsonPropertyName("dock")]
        public DockDto? Dock { get; set; }

        public ScheduleDto() { }
    }

    public class Schedule {
        public int Id { get; set; }
        public TimeOnly Time { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime UpdatedAt { get; set; }
        public int RouteId { get; set; }
        public Route Route { get; set; }
        public int DockId { get; set; }
        public Dock Dock { get; set; }

        public Schedule() { }
        public Schedule(ScheduleDto data) {
            if(data != null) {
                this.Id = data.Id;
                this.Time = data.Time;
                this.CreatedAt = data.CreatedAt;
                this.UpdatedAt = data.UpdatedAt;
                this.RouteId = data.RouteId;
                if (data.Route != null) {
                    this.Route = new Route(data.Route);
                }
                this.DockId = data.DockId;
                if (data.Dock != null) {
                    this.Dock = Dock.Create(data.Dock);
                }
            }
        }

    }

}
