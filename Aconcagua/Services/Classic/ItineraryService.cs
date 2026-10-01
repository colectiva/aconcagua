using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface ItineraryService {
        ApiRequest<ItineraryDto, Itinerary> SpringFind(int id);
        ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringList();
        ApiRequest<SpringPageRes<EmbeddedItineraries>, Page<Itinerary>> SpringPage(int page, int size);
        ApiRequest<ItineraryDto, Itinerary> SpringCreate(int dockId, string name, string description);
        ApiRequest<ItineraryDto, Itinerary> SpringUpdate(int id, int dockId, string name, string description);
        ApiRequest<ItineraryDto, Itinerary> SpringDelete(int id);
        ApiRequest<SpringRes<EmbeddedStopovers>, List<Stopover>> SpringGetStopovers(int itineraryId);
        ApiRequest<StopoverDto, Stopover> SpringAddStopover(int itineraryId, int dockId, int distance);
        ApiRequest<string, string> SpringDeleteStopover(int stopoverId);
        ApiRequest<BulkTaskResponse, BulkTaskResponse> CopyStopovers(StopoverCopyRequest request);
    }
}
