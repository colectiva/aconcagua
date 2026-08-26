using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface DockService {

        ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> FindNearestDocks(PointLatLng position, int count);
        ApiRequest<ApiResponse<List<DockDto>>, List<Dock>> List();

        ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> SpringList();
        ApiRequest<SpringPageRes<EmbeddedDocks>, Page<Dock>> SpringPage(int page, int size);

        ApiRequest<DockDto, Dock> Create(DockCreationRequest request);
        ApiRequest<DockDto, Dock> Update(int id, DockCreationRequest request);
        ApiRequest<string, string> Delete(int id);


        [Obsolete]
        Task<Dock?> __deprecated_Create(DockCreationRequest request);

        [Obsolete]
        Task<Dock?> __deprecated_Update(int id, DockCreationRequest request);

        [Obsolete]
        Task<List<Dock>> GetDocksAsync();

        [Obsolete]
        Task<Boolean> deleteAsync(int dockId);

        [Obsolete]
        Task<List<Dock>> NearestDocks(PointLatLng position, int count);
    }
}
