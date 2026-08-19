using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface RouteService {

        ApiRequest<ApiResponse<List<RouteDto>>, List<Route>> List();
        ApiRequest<ApiResponse<RouteDto>, Route> Find(int id);
        ApiRequest<ApiResponse<List<ScheduleDto>>, List<ScheduleDto>> GetSchedules(int id);
        ApiRequest<RouteDto, Route> Create(RouteCreationRequest request);
        ApiRequest<ApiResponse<RouteDto>, Route> Update(int id, RouteUpdateRequest request);
        ApiRequest<string, string> Delete(int id);
        ApiRequest<ApiResponse<ScheduleDto>, ScheduleDto> CreateSchedule(int routeId, int dockId, TimeOnly time);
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
