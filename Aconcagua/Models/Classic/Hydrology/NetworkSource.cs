using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Models.Classic.Hydrology {
    public class NetworkSource {
        [JsonProperty("id")]
        public long Id { get; set; }
        [JsonProperty("name")]
        public string Name { get; set; }
    }

    public class EmbeddedNetworkSource {
        [JsonProperty("networkSources")]
        public List<NetworkSource> NetworkSources { get; set; }
    }



}
