using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface RouteService {
        string ToURI(int id);
        ApiRequest<RouteDto, Route> SpringFind(int id);
        ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringList();
        ApiRequest<SpringRes<EmbeddedRoute>, List<Route>> FindByBranch(int branchId);
        ApiRequest<SpringPageRes<EmbeddedRoute>, Page<Route>> SpringPage(int page, int size);
        ApiRequest<SpringPageRes<EmbeddedSchedules>, Page<Schedule>> SpringGetSchedules(int id);
        ApiRequest<RouteDto, Route> SpringCreate(RouteCreationRequest request);
        ApiRequest<RouteDto, Route> SpringUpdate(int id, RouteUpdateRequest request);
        ApiRequest<RouteDto, Route> SpringDelete(int id);
        ApiRequest<ScheduleDto, Schedule> SpringCreateSchedule(int routeId, int dockId, TimeOnly time);
        ApiRequest<ScheduleDto, Schedule> SpringDeleteSchedule(int scheduleId);

        ApiRequest<RouteConditionDto, RouteCondition> AddCondition(RouteConditionCreationRequest request);
        ApiRequest<SpringRes<EmbeddedRouteCondition>, List<RouteCondition>> GetConditions(int routeId);
        ApiRequest<RouteConditionDto, RouteCondition> DeleteCondition(int conditionId);
    }
}
