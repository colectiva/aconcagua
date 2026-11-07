using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {

    public class TripQuery {
        [JsonProperty("origin")]
        public int Origin { get; set; }
        [JsonProperty("destination")]
        public int Destination { get; set; }
        [JsonProperty("time")]
        public TimeOnly Time { get; set; }
        [JsonProperty("date")]
        public DateOnly Date { get; set; }
        [JsonProperty("minTransferMinutes")]
        public int MinTransferMinutes { get; set; } = 10;
        [JsonProperty("maxTransfers")]
        public int MaxTransfers { get; set; } = 2;
        [JsonProperty("limit")]
        public int Limit { get; set; } = 10;

        public TripQuery() { }
    }

    public class StopDto {
        [JsonProperty("id")]
        public long Id { get; set; }
        [JsonProperty("time")]
        public TimeOnly Time { get; set; }
        [JsonProperty("dock")]
        public DockDto Dock { get; set; }
        public StopDto() { }
    }

    public class Stop {
        public long Id { get; set; }
        public TimeOnly Time { get; set; }
        public Dock Dock { get; set; }

        public Stop() { }

        public Stop(StopDto dto) {
            this.Id = dto.Id;
            this.Time = dto.Time;
            this.Dock = Dock.Create(dto.Dock);
        }

        public static Stop Mapper(StopDto dto) {
            return new Stop(dto);
        }
    }

    public class LegDto {
        [JsonProperty("start")]
        public StopDto Start { get; set; }
        [JsonProperty("end")]
        public StopDto End { get; set; }
        [JsonProperty("route")]
        public RouteDto Route { get; set; }
        [JsonProperty("branch")]
        public BranchDto Branch { get; set; }
        [JsonProperty("status")]
        public RouteStatus Status { get; set; }
        [JsonProperty("operation")]
        public DailyOperationDto Operation { get; set; }

        public LegDto() { }
    }

    public class Leg {
        public Stop Start { get; set; }
        public Stop End { get; set; }
        public Route Route { get; set; }
        public Branch Branch { get; set; }
        public RouteStatus Status { get; set; }
        public DailyOperation Operation { get; set; }

        public Leg() { }
        public Leg(LegDto dto) {
            this.Start = Stop.Mapper(dto.Start);
            this.End = Stop.Mapper(dto.End);
            this.Route = Route.Mapper(dto.Route);
            this.Branch = Branch.Mapper(dto.Branch);
            this.Status = dto.Status;
            this.Operation = DailyOperation.Mapper(dto.Operation);
        }
        public static Leg Mapper(LegDto dto) {
            return new Leg(dto);
        }
    }

    public class TripDto {
        [JsonProperty("departureTime")]
        public TimeOnly DepartureTime { get; set; }
        [JsonProperty("arrivalTime")]
        public TimeOnly ArrivalTime { get; set; }
        [JsonProperty("durationMinutes")]
        public int Duration { get; set; }
        [JsonProperty("transfers")]
        public int Transfers { get; set; }
        [JsonProperty("connectionUncertain")]
        public bool ConnectionUncertain { get; set; }

        [JsonProperty("legs")]
        public List<LegDto> Legs { get; set; }

        public TripDto() { }

    }

    public class Trip {
        public TimeOnly DepartureTime { get; set; }
        public TimeOnly ArrivalTime { get; set; }
        public int Duration { get; set; }
        public int Transfers { get; set; }
        public bool ConnectionUncertain { get; set; }
        public List<Leg> Legs { get; set; }
        public Trip() { }
        public Trip(TripDto dto) {
            this.DepartureTime = dto.DepartureTime;
            this.ArrivalTime = dto.ArrivalTime;
            this.Duration = dto.Duration;
            this.Transfers = dto.Transfers;
            this.ConnectionUncertain = dto.ConnectionUncertain;
            this.Legs = dto.Legs.ConvertAll(Leg.Mapper);
        }
        public static Trip Mapper(TripDto dto) {
            return new Trip(dto);
        }
    }



}
