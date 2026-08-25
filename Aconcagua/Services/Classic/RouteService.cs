using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface RouteService {
        ApiRequest<RouteDto, Route> SpringFind(int id);
        ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringList();
        ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringPage(int page, int size);
        ApiRequest<SpringPageRes<EmbeddedSchedules>, Page<Schedule>> SpringGetSchedules(int id);
        ApiRequest<RouteDto, Route> SpringCreate(RouteCreationRequest request);
        ApiRequest<RouteDto, Route> SpringUpdate(int id, RouteUpdateRequest request);
        ApiRequest<RouteDto, Route> SpringDelete(int id);
        ApiRequest<ScheduleDto, Schedule> SpringCreateSchedule(int routeId, int dockId, TimeOnly time);
        ApiRequest<ScheduleDto, Schedule> SpringDeleteSchedule(int scheduleId);

        [Obsolete]
        ApiRequest<ApiResponse<List<RouteDto>>, List<Route>> List();
        [Obsolete]
        ApiRequest<ApiResponse<RouteDto>, Route> Find(int id);
        [Obsolete]
        ApiRequest<ApiResponse<List<ScheduleDto>>, List<ScheduleDto>> GetSchedules(int id);
        [Obsolete]
        ApiRequest<RouteDto, Route> Create(RouteCreationRequest request);
        [Obsolete]
        ApiRequest<ApiResponse<RouteDto>, Route> Update(int id, RouteUpdateRequest request);
        [Obsolete]
        ApiRequest<string, string> Delete(int id);
        [Obsolete]
        ApiRequest<ApiResponse<ScheduleDto>, ScheduleDto> CreateSchedule(int routeId, int dockId, TimeOnly time);
        [Obsolete]
        ApiRequest<string, string> DeleteSchedule(int id);
        [Obsolete]
        Task<List<Route>> _List();
        [Obsolete]
        Task<Route?> Get(int id);
        [Obsolete]
        Task<Route?> _Create(RouteCreationRequest request);
        [Obsolete]
        Task<Route?> _Update(int id, RouteUpdateRequest request);
        [Obsolete]
        Task<bool> _Delete(int id);
        [Obsolete]
        Task<List<ScheduleDto>> GetSchedulesFrom(int id);
        [Obsolete]
        Task<ScheduleDto?> createSchedule(int routeId, int dockId, TimeOnly time);
        [Obsolete]
        Task<bool> deleteSchedule(int scheduleId);
    }
}
