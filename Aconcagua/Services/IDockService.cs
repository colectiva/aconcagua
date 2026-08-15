using Aconcagua.Models;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface IDockService {
        Task<List<Dock>> GetDocksAsync();
        Task<Boolean> deleteAsync(int dockId);
        Task<List<Dock>> NearestDocks(PointLatLng position, int count);
    }
}
