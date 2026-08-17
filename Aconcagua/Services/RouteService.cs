using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface RouteService {
        Task<List<Route>> List();
        Task<Route?> Get(int id);
        Task<Route?> Create(RouteCreationRequest request);
        Task<Route?> Update(int id, RouteUpdateRequest request);
        Task<bool> Delete(int id);
        Task<List<ScheduleDto>> GetSchedulesFrom(int id);
        Task<ScheduleDto?> createSchedule(int routeId, int dockId, TimeOnly time);
        Task<bool> deleteSchedule(int scheduleId);
    }
}
