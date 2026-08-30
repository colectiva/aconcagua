using Aconcagua.Models.Api;
using Aconcagua.Models.Map;

namespace Aconcagua.Services.Map {
    public interface PointService {
        ApiRequest<Point, Point> Create(PointCreationRequest request);
        ApiRequest<List<Point>, List<Point>> ListAll();
        ApiRequest<List<Point>, List<Point>> ListByVia(int viaId);
        ApiRequest<Point, Point> FindById(long id);
        ApiRequest<Point, Point> Edit(long id, PointUpdateRequest request);
        ApiRequest<Point, Point> ConnectNavigable(long originId, NavigableConnectionRequest request);
        ApiRequest<NavigablePointResponse, NavigablePointResponse> CreatePointAndNavigable(long originId, NavigablePointRequest request);
    }
}
