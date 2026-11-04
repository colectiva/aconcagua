using Aconcagua.Models.Classic;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows.Data;

namespace Aconcagua.Models.Api.Queries {

    

    public class NextTripRequest {
        public int OriginId { get; set; }
        public int DestinationId { get; set; }
        public TimeOnly Time { get; set; }
        public char Weekday { get; set; }
        public DateOnly Date { get; set; }
    }

    public class DockRouteRequest {
        [JsonPropertyName("originDockId")]
        public int OriginDockId { get; set; }

        [JsonPropertyName("destinationDockId")]
        public int DestinationDockId { get; set; }
    }

    public class DockRouteResponse {
        [JsonPropertyName("routeId")]
        public string RouteId { get; set; }

        [JsonPropertyName("originDockId")]
        public long OriginDockId { get; set; }

        [JsonPropertyName("destinationDockId")]
        public long DestinationDockId { get; set; }

        [JsonPropertyName("coordinates")]
        public List<DockRouteCoordinate> Coordinates { get; set; } = new();
    }

    public class DockRouteCoordinate {
        [JsonPropertyName("sequence")]
        public int Sequence { get; set; }

        [JsonPropertyName("latitude")]
        public double Latitude { get; set; }

        [JsonPropertyName("longitude")]
        public double Longitude { get; set; }
    }


    public class TripPairDto {
        [JsonPropertyName("start")]
        public ScheduleDto Start { get; set; }
        [JsonPropertyName("end")]
        public ScheduleDto End { get; set; }

        public TripPairDto() { }
    }

    public class TripPair {
        public Schedule Start { get; set; }
        public Schedule End { get; set; }
        public TripPair() { }
        public TripPair(TripPairDto data) : this() {
            if (data != null) {
                this.Start = new Schedule(data.Start);
                this.End = new Schedule(data.End);
            }
        }
        public static TripPair Mapper(TripPairDto x) {
            return new TripPair(x);
        }
    }

    public class NextTripDto {
        [JsonPropertyName("start")]
        public ScheduleDto Start { get; set; }
        [JsonPropertyName("end")]
        public ScheduleDto End { get; set; }
        [JsonPropertyName("route")]
        public RouteDto Route { get; set; }
        [JsonPropertyName("status")]
        public RouteStatus Status { get; set; }
        [JsonPropertyName("operation")]
        public DailyOperationDto? Operation { get; set; }
        [JsonPropertyName("originalSchedule")]
        public TripPairDto? OriginalSchedule { get; set; }
        [JsonPropertyName("branch")]
        public BranchDto Branch { get; set; }

        public NextTripDto() { }
    }
    public class NextTrip {
        public Schedule Start { get; set; }
        public Schedule End { get; set; }
        public Route Route { get; set; }
        public RouteStatus Status { get; set; }
        public DailyOperation? Operation { get; set; }
        public TripPair? OriginalSchedule { get; set; }
        public Branch Branch { get; set; }
        public NextTrip() { }
        public NextTrip(NextTripDto data): this() {
            if(data != null) {
                this.Start = new Schedule(data.Start);
                this.End = new Schedule(data.End);
                if(data.Route != null) {
                    this.Route = new Route(data.Route);
                }
                this.Status = data.Status;
                if (data.Operation != null) {
                    this.Operation = DailyOperation.Mapper(data.Operation);
                }
                if (data.OriginalSchedule != null) {
                    this.OriginalSchedule = new TripPair(data.OriginalSchedule);
                }
                if(data.Branch != null) {
                    this.Branch = new Branch(data.Branch);
                }
            }
        }

        public static NextTrip Mapper(NextTripDto x) {
            return new NextTrip(x);
        }

    }


}
