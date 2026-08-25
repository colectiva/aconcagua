using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Api {
    public interface QueryService {
        ApiRequest<List<NextTripDto>, List<NextTrip>> SpringFindNextTrip(NextTripRequest request);

        [Obsolete]
        Task<List<NextTrip>> FindNextTrip(NextTripRequest request);

    }
}
