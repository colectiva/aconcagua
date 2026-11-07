
using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic {
    public class BranchDto {
        [JsonPropertyName("availability")]
        public string Availability { get; set; }
        [JsonPropertyName("company")]
        public Company Company { get; set; }
        [JsonPropertyName("createdAt")]
        public DateTime CreatedAt { get; set; }
        [JsonPropertyName("deletedAt")]
        public DateTime? DeletedAt { get; set; }
        [JsonPropertyName("updatedAt")]
        public DateTime? UpdatedAt { get; set; }
        [JsonPropertyName("departureDock")]
        public DockDto DepartureDock { get; set; }
        [JsonPropertyName("departureTime")]
        public TimeOnly DepartureTime { get; set; }
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("routes")]
        public List<RouteDto> Routes { get; set; }
        public BranchDto() { }
    }
    public class Branch {
        public int Id { get; set; }
        public string Name { get; set; }
        public Availability Availability { get; set; }
        public Company Company { get; set; }
        public Dock DepartureDock { get; set; }
        public TimeOnly DepartureTime { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }
        public List<Route> Routes { get; set; }
        [System.Text.Json.Serialization.JsonIgnore]
        public string PrettyPrint {
            get {
                return $"[{Id}] {Name} de las {DepartureTime} ({Company.Name})";
            }
        }
        public Branch() {

        }
        public Branch(BranchDto dto) {
            this.Id = dto.Id;
            this.Name = dto.Name;
            this.Availability = new Availability(dto.Availability);
            this.Company = dto.Company;
            if(dto.DepartureDock != null) this.DepartureDock = Dock.Create(dto.DepartureDock);
            this.DepartureTime = dto.DepartureTime;
            this.CreatedAt = dto.CreatedAt;
            this.UpdatedAt = dto.UpdatedAt;
            this.DeletedAt = dto.DeletedAt;
            if (dto.Routes != null) {
                this.Routes = new List<Route>();
                foreach (var item in dto.Routes) {
                    this.Routes.Add(new Route(item));
                }
            }
        }

        public static Branch Mapper(BranchDto dto) {
            return new Branch(dto);
        }
    }


    public class EmbeddedBranch : IEmbedded<BranchDto> {
        [JsonPropertyName("branches")]
        public List<BranchDto> Items { get; set; }
    }

    public class BranchRequestFromDockDto {
        [JsonPropertyName("name")]
        public string Name { get; set; }
        [JsonPropertyName("availability")]
        public string Availability { get; set; }
        [JsonPropertyName("company")]
        public int CompanyId { get; set; }
        [JsonPropertyName("departureDock")]
        public int DepartureDock { get; set; }
        [JsonPropertyName("departureTime")]
        public TimeOnly DepartureTime { get; set; }

        public BranchRequestFromDockDto() { }

    }

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum RouteStatus {
        OK,
        LOW_TIDE,
        HIGH_TIDE,
        UNKNOWN
    }

    public class DepartureDto {
        [JsonPropertyName("branch")]
        public BranchDto Branch { get; set; }
        [JsonPropertyName("expectedRoute")]
        public RouteDto? ExpectedRoute { get; set; }
        [JsonPropertyName("status")]
        public RouteStatus Status { get; set; }
        [JsonPropertyName("operation")]
        public DailyOperationDto? Operation {
            get; set;

        } }

        public class Departure {
            public Branch Branch { get; set; }
            public Route? ExpectedRoute { get; set; }
            public RouteStatus Status { get; set; }
            public DailyOperation? Operation { get; set; }

            public Departure(DepartureDto dto) {
                this.Branch = new Branch(dto.Branch);
                if (dto.ExpectedRoute != null) {
                    this.ExpectedRoute = new Route(dto.ExpectedRoute);
                }
                this.Status = dto.Status;
                if (dto.Operation != null) {
                    this.Operation = new DailyOperation(dto.Operation);
                }
            }

            public static Departure Mapper(DepartureDto dto) {
                return new Departure(dto);
            }
        }

    }