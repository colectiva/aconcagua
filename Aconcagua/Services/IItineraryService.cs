using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface IItineraryService {

        Task<List<ItineraryDto>> list();
        Task<List<Stopover>> list(int itineraryId);

    }
}
