using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface ItineraryService {
        Task<List<ItineraryDto>> list();
        Task<List<Stopover>> list(int itineraryId);
        Task<ItineraryDto> findById(int id);
        Task<ItineraryDto?> create(int dockId, string name, string description);
        Task<ItineraryDto?> edit(int id, int dockId, string name, string description);
        Task<bool> delete(int id);
        Task<bool> createStopover(int itineraryId, int dockId, int distance);
        Task<bool> deleteStopover(int stopoverId);
    }
}
