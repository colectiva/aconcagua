using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using System.Net.Http;
using System.Net.Http.Headers;

namespace Aconcagua.Services.Classic.Impl {
    public class ItineraryServiceImpl: ItineraryService {
        private readonly HttpClient _httpClient;
        private readonly AuthService _authService;
        private readonly ApiService api;
        public ItineraryServiceImpl(HttpClient httpClient, AuthService authService) {
            _httpClient = httpClient;
            _authService = authService;
            _httpClient.DefaultRequestHeaders.Add("Accept", "application/json");
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", _authService.Token);
            this.api = new ApiServiceImpl(httpClient, authService);
        }
        public string BuildDockURI(int dockId) {
            return $"{_authService.BaseUrl}/api/docks/{dockId}";
        }
        public string BuildItineraryURI(int dockId) {
            return $"{_authService.BaseUrl}/api/itineraries/{dockId}";
        }
        public ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringList() {
            return api
                .Get<SpringPageRes<EmbeddedItineraries>>("/api/itineraries")
                .Map(Page<Itinerary>.FromEmbedded<ItineraryDto, EmbeddedItineraries>(Itinerary.Mapper))
                .Json();
        }
        public ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringPage(int page, int size) {
            return api
                .Get<SpringPageRes<EmbeddedItineraries>>("/api/itineraries")
                .Query(new { page, size })
                .Map(Page<Itinerary>.FromEmbedded<ItineraryDto, EmbeddedItineraries>(Itinerary.Mapper))
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringFind(int id) {
            return api
                .Get<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Map(Itinerary.Mapper)
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringCreate(int dockId, string name, string description) {
            return api
                .Post<ItineraryDto>("/api/itineraries")
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Query(new { projection = "populated" })
                .Map(Itinerary.Mapper)
                .Json().Debug();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringUpdate(int id, int dockId, string name, string description) {
            return api
                .Put<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Map(Itinerary.Mapper)
                .Json().Debug();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringDelete(int id) {
            return api
                .Delete<ItineraryDto>($"/api/itineraries/{id}")
                .Debug()
                .Map(Itinerary.Mapper);
        }
        public ApiRequest<SpringRes<EmbeddedStopovers>, List<Stopover>> SpringGetStopovers(int itineraryId) {
            return api
                .Get<SpringRes<EmbeddedStopovers>>($"/api/itineraries/{itineraryId}/stopovers")
                .Json()
                .Query(new { projection = "populated" })
                .Debug()
                .Map(raw => raw.Embedded.Items.ConvertAll(Stopover.Mapper));
        }
        public ApiRequest<StopoverDto, Stopover> SpringAddStopover(int itineraryId, int dockId, int distance) {
            return api
                .Post<StopoverDto>("/api/stopovers")
                .Query(new { projection = "populated" })
                .SetPayload(new {
                    itinerary = BuildItineraryURI(itineraryId),
                    dock = BuildDockURI(dockId),
                    distance
                })
                .Map(Stopover.Mapper)
                .Json().Debug();
        }
        public ApiRequest<string, string> SpringDeleteStopover(int stopoverId) {
            return api
                .Delete<string>($"/api/stopovers/{stopoverId}")
                .Debug()
                .ExpectNoContent();
        }


        public ApiRequest<BulkTaskResponse, BulkTaskResponse> CopyStopovers(StopoverCopyRequest request) {
            return api
                .Post<BulkTaskResponse>("/stopovers/copy")
                .SetPayload(request)
                .Json().Debug();
        }

    }
}
