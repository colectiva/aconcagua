using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Queries;
using Aconcagua.Models.Classic;

namespace Aconcagua.Services.Api {
    public interface QueryService {
        ApiRequest<List<NextTripDto>, List<NextTrip>> SpringFindNextTrip(NextTripRequest request);
        ApiRequest<DockRouteResponse, DockRouteResponse> FindDockRoute(int routeId, DockRouteRequest request);
        ApiRequest<List<TripDto>, List<Trip>> FindCombinedTrips(TripQuery query);
    }
}
