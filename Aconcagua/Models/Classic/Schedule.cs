using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    public class ScheduleDto {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("time")]
        public TimeOnly Time { get; set; }
        [JsonPropertyName("route")]
        public RouteDto? Route { get; set; }
        [JsonPropertyName("dock")]
        public DockDto? Dock { get; set; }

        public ScheduleDto() { }
    }

    public class Schedule {
        public int Id { get; set; }
        public TimeOnly Time { get; set; }
        public Route Route { get; set; }
        public Dock Dock { get; set; }

        public Schedule() { }
        public Schedule(ScheduleDto data) {
            if(data != null) {
                this.Id = data.Id;
                this.Time = data.Time;
                if (data.Route != null) {
                    this.Route = new Route(data.Route);
                }
                if (data.Dock != null) {
                    this.Dock = Dock.Create(data.Dock);
                }
            }
        }
        public static Schedule Mapper(ScheduleDto data) {
            return new Schedule(data);
        }

    }

    public class EmbeddedSchedules: IEmbedded<ScheduleDto> {
        [JsonPropertyName("schedules")]
        public List<ScheduleDto> Items { get; set; }
    }

}
