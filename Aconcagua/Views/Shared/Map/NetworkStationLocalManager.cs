using Aconcagua.Models.Classic.Hydrology;
using Aconcagua.Views.Tide.Controls;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Views.Shared.Map {
    public interface NetworkStationLocalManager {
        Task RefreshStations();
        NetworkStationMarker? AddOrUpdate(NetworkStation station);
        NetworkStationMarker? GetById(long id);
        void Remove(long id);
        void Clear();
    }
}
