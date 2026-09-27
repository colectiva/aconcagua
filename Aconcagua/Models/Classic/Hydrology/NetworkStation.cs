using GMap.NET;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Models.Classic.Hydrology {
    public class NetworkStation {
        [JsonProperty("id")]
        public long Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
        [JsonProperty("latitude")]
        public double Latitude { get; set; }
        [JsonProperty("longitude")]
        public double Longitude { get; set; }
        [JsonProperty("river")]
        public string River { get; set; }
        [JsonProperty("warningLevel")]
        public double? WarningLevel { get; set; }
        [JsonProperty("evacuationLevel")]
        public double? EvacuationLevel { get; set; }
        [JsonProperty("lowTideLevel")]
        public double? LowTideLevel { get; set; }
        [JsonProperty("source")]
        public NetworkSource Source { get; set; }
        [JsonProperty("lastTide")]
        public Tide? LastTide { get; set; }

        [System.Text.Json.Serialization.JsonIgnore]
        public string LastTideHeight =>
        LastTide?.Value.ToString("0.00") ?? "—";

        [System.Text.Json.Serialization.JsonIgnore]
        public string LastTideTime {
            get {
                if (LastTide == null)
                    return "—";

                var date = LastTide.Start.ToLocalTime();

                if (date.Date == DateTime.Today)
                    return date.ToString("HH:mm");

                if (date.Date == DateTime.Today.AddDays(-1))
                    return $"Ayer, {date:HH:mm}";

                return date.ToString("dd/MM HH:mm");
            }
        }

        [System.Text.Json.Serialization.JsonIgnore]
        public PointLatLng Position {
            get {
                return new PointLatLng(Latitude, Longitude);
            }
        }
        public NetworkStation() { }
    }

    public class EmbeddedNetworkStations {
        [JsonProperty("networkStations")]
        public List<NetworkStation> NetworkStations { get; set; }
    }
}
