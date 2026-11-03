using Aconcagua.Models.Api;
using Aconcagua.Models.Map;

namespace Aconcagua.Services.Map {
    public interface PointService {
        ApiRequest<Point, Point> Create(PointCreationRequest request);
        ApiRequest<List<Point>, List<Point>> ListAll();
        ApiRequest<List<Point>, List<Point>> ListByVia(int viaId);
        ApiRequest<Point, Point> FindById(long id);
        ApiRequest<Point, Point> Edit(long id, PointUpdateRequest request);
        ApiRequest<object, object> Delete(long id);
        ApiRequest<Point, Point> ConnectNavigable(long originId, NavigableConnectionRequest request);
        ApiRequest<NavigablePointResponse, NavigablePointResponse> CreatePointAndNavigable(long originId, NavigablePointRequest request);
        ApiRequest<Point, Point> ConnectWalkable(long originId, WalkableConnectionRequest request);
        ApiRequest<NavigablePointResponse, NavigablePointResponse> CreatePointAndWalkable(long originId, WalkablePointRequest request);
        ApiRequest<List<Point>, List<Point>> FindInArea(double n, double s, double w, double e);
        ApiRequest<List<Point>, List<Point>> BulkLoad(TnetFile tnetFile);

        ApiRequest<List<Point>, List<Point>> LoadRouteServiceables(string routeId);
        ApiRequest<Point, Point> ConnectRoute(long originId, ServiceableRouteRequest request);
        ApiRequest<object, object> DeleteServiceable(long id);
        ApiRequest<object, object> DeleteNavigable(long id);
        ApiRequest<object, object> DeleteWalkable(long id);

        ApiRequest<object, object> UpdateNavigableDistance(long id, double distance);
        ApiRequest<object, object> UpdateWalkableDistance(long id, double distance);
    }
}
