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
                .Json()
                .Map(raw => {
                    var page = new Page<Itinerary>();
                    foreach (var el in raw.Embedded.Itineraries) {
                        if (el != null)
                            page.Content.Add(new Itinerary(el));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }
        public ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringPage(int page, int size) {
            return api
                .Get<SpringPageRes<EmbeddedItineraries>>("/api/itineraries")
                .Json()
                .Query(new { page, size })
                .Map(raw => {
                    var page = new Page<Itinerary>();
                    foreach (var el in raw.Embedded.Itineraries) {
                        if (el != null)
                            page.Content.Add(new Itinerary(el));
                    }
                    page.Pageable = raw.Page;
                    return page;
                });
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringFind(int id) {
            return api
                .Get<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Json()
                .Map(raw => {
                    return new Itinerary(raw);
                });
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringCreate(int dockId, string name, string description) {
            return api
                .Post<ItineraryDto>("/api/itineraries")
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Map(x => {
                    return new Itinerary(x);
                })
                .Query(new { projection = "populated" })
                .Debug()
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringUpdate(int id, int dockId, string name, string description) {
            return api
                .Put<ItineraryDto>($"/api/itineraries/{id}")
                .Query(new { projection = "populated" })
                .Debug()
                .SetPayload(new { dock = BuildDockURI(dockId), name, description })
                .Map(raw => new Itinerary(raw))
                .Json();
        }
        public ApiRequest<ItineraryDto, Itinerary> SpringDelete(int id) {
            return api
                .Delete<ItineraryDto>($"/api/itineraries/{id}")
                .Debug()
                .Map(raw => new Itinerary(raw));
        }
        public ApiRequest<SpringRes<EmbeddedStopovers>, List<Stopover>> SpringGetStopovers(int itineraryId) {
            return api
                .Get<SpringRes<EmbeddedStopovers>>($"/api/itineraries/{itineraryId}/stopovers")
                .Json()
                .Query(new { projection = "populated" })
                .Debug()
                .Map(raw => {
                    var list = new List<Stopover>();
                    if (raw != null) { foreach (var item in raw.Embedded.Stopovers) { list.Add(new Stopover(item)); } }
                    return list;
                });
        }
        public ApiRequest<StopoverDto, Stopover> SpringAddStopover(int itineraryId, int dockId, int distance) {
            return api
                .Post<StopoverDto>("/api/stopovers")
                .Query(new { projection = "populated" })
                .Debug()
                .SetPayload(new {
                    itinerary = BuildItineraryURI(itineraryId),
                    dock = BuildDockURI(dockId),
                    distance
                })
                .Json()
                .Map(x => new Stopover(x));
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
