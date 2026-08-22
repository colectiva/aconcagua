using Aconcagua.Models;
using Aconcagua.Models.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface QueryService {
        ApiRequest<List<NextTripDto>, List<NextTrip>> SpringFindNextTrip(NextTripRequest request);

        [Obsolete]
        Task<List<NextTrip>> FindNextTrip(NextTripRequest request);

    }
}
