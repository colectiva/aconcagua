using Aconcagua.Models.Queries;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface QueryService {

        Task<List<NextTrip>> FindNextTrip(NextTripRequest request);

    }
}
