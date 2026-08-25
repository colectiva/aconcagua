using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Api.Queries {
    public class NextTripRequest {
        public int OriginId { get; set; }
        public int DestinationId { get; set; }
        public TimeOnly Time { get; set; }
        public char Weekday { get; set; }
    }
    public class NextTripDto {
        [JsonPropertyName("start")]
        public ScheduleDto Start { get; set; }
        [JsonPropertyName("end")]
        public ScheduleDto End { get; set; }
        public NextTripDto() { }
    }
    public class NextTrip {
        public Schedule Start { get; set; }
        public Schedule End { get; set; }
        public NextTrip() { }
        public NextTrip(NextTripDto data): this() {
            if(data != null) {
                this.Start = new Schedule(data.Start);
                this.End = new Schedule(data.End);
            }
        }
    }
}
