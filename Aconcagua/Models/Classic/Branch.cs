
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
            this.DepartureDock = Dock.Create(dto.DepartureDock);
            this.DepartureTime = dto.DepartureTime;
            this.CreatedAt = dto.CreatedAt;
            this.UpdatedAt = dto.UpdatedAt;
            this.DeletedAt = dto.DeletedAt;
        }
    }

    public class EmbeddedBranch {
        [JsonPropertyName("branches")]
        public List<BranchDto> Branches { get; set; }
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

}
