using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface ItineraryService {

        ApiRequest<ApiResponse<List<ItineraryDto>>, List<ItineraryDto>> List();
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Find(int id);
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Create(int dockId, string name, string description);
        ApiRequest<ApiResponse<ItineraryDto>, ItineraryDto> Update(int id, int dockId, string name, string description);
        ApiRequest<string, string> Delete(int id);
        ApiRequest<ApiResponse<List<StopoverDto>>, List<Stopover>> GetStopovers(int itineraryId);
        ApiRequest<ApiResponse<StopoverDto>, Stopover> AddStopover(int itineraryId, int dockId, int distance);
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
        Task<bool> createStopover(int itineraryId, int dockId, int distance);
        Task<bool> deleteStopover(int stopoverId);
    }
}
