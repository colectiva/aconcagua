using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Queries;

namespace Aconcagua.Services.Api {
    public interface QueryService {
        ApiRequest<List<NextTripDto>, List<NextTrip>> SpringFindNextTrip(NextTripRequest request);
    }
}
