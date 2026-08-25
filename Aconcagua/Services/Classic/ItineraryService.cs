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


        [Obsolete]
        ApiRequest<ApiResponse<List<ItineraryDto>>, List<ItineraryDto>> List();
        [Obsolete]
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Find(int id);
        [Obsolete]
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Create(int dockId, string name, string description);
        [Obsolete]
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Update(int id, int dockId, string name, string description);
        [Obsolete]
        ApiRequest<string, string> Delete(int id);
        [Obsolete]
        ApiRequest<ApiResponse<List<StopoverDto>>, List<Stopover>> GetStopovers(int itineraryId);
        [Obsolete]
        ApiRequest<ApiResponse<StopoverDto>, Stopover> AddStopover(int itineraryId, int dockId, int distance);
        [Obsolete]
        ApiRequest<string, string> DeleteStopover(int stopoverId);

        [Obsolete]
        Task<List<ItineraryDto>> list();
        [Obsolete]
        Task<List<Stopover>> list(int itineraryId);
        [Obsolete]
        Task<ItineraryDto> findById(int id);
        [Obsolete]
        Task<ItineraryDto?> create(int dockId, string name, string description);
        [Obsolete]
        Task<ItineraryDto?> edit(int id, int dockId, string name, string description);
        [Obsolete]
        Task<bool> delete(int id);
        [Obsolete]
        Task<bool> createStopover(int itineraryId, int dockId, int distance);
        [Obsolete]
        Task<bool> deleteStopover(int stopoverId);
    }
}
