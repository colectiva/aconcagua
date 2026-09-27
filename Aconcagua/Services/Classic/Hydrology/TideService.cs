using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;
using System.Text.Json.Serialization;

namespace Aconcagua.Services.Classic.Hydrology {
    public class EmbbeddedRes<T> {
        [JsonPropertyName("_embedded")]
        public T Data { get; set; }
    }
    public interface TideService {
        ApiRequest<EmbbeddedRes<EmbeddedTides>, List<Tide>> TopData(long stationId);
        ApiRequest<EmbbeddedRes<EmbeddedTides>, List<Tide>> TodayForecast(long stationId);
    }
}
