using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Text.Json.Serialization;
using System.Windows;
using System.Windows.Data;

namespace Aconcagua.Models.Classic {

    

    [JsonConverter(typeof(JsonStringEnumConverter))]
    public enum OperationStatus {
        CONFIRMED, DELAYED, CANCELLED
    }

    

    public class DailyOperationDto {
        [JsonPropertyName("id")]
        public int Id { get; set; }
        [JsonPropertyName("forcedRoute")]
        public RouteDto? ForcedRoute { get; set; }
        [JsonPropertyName("forcedStatus")]
        public OperationStatus? ForcedStatus { get; set; }
        [JsonPropertyName("operationDate")]
        public DateOnly OperationDate { get; set; }
        [JsonPropertyName("manualMessage")]
        public string ManualMessage { get; set; } = "";

        public DailyOperationDto() { }
    }


    public class DailyOperationCreationDto {
        [JsonPropertyName("branch")]
        public string? Branch { get; set; }
        [JsonPropertyName("forcedRoute")]
        public string? ForcedRoute { get; set; }
        [JsonPropertyName("forcedStatus")]
        public OperationStatus? ForcedStatus { get; set; }
        [JsonPropertyName("operationDate")]
        public DateOnly OperationDate { get; set; }
        [JsonPropertyName("manualMessage")]
        public string ManualMessage { get; set; } = "";

        public DailyOperationCreationDto() { }
    }

    public class DailyOperation {
        public int Id { get; set; }
        public Route? ForcedRoute { get; set; }
        public OperationStatus? ForcedStatus { get; set; }
        public DateOnly OperationDate { get; set; }
        public string ManualMessage { get; set; } = "";
        
        public DailyOperation() { }

        public DailyOperation(DailyOperationDto dto) {
            if(dto != null) {
                this.Id = dto.Id;
                this.ForcedRoute = dto.ForcedRoute != null ? new Route(dto.ForcedRoute) : null;
                this.ForcedStatus = dto.ForcedStatus;
                this.OperationDate = dto.OperationDate;
                this.ManualMessage = dto.ManualMessage;
            }
        }

        public static DailyOperation Mapper(DailyOperationDto dto) {
            return new DailyOperation(dto);
        }
    }
}
