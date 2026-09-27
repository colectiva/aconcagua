using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic.Hydrology {
    public interface NetworkStationService {
        ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> Search();
        ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> SearchSync(int page, int size);
        ApiRequest<SpringPageRes<EmbeddedNetworkStations>, Page<NetworkStation>> SearchBySource(long sourceId);
        ApiRequest<NetworkStation, NetworkStation> FindById(long id);
    }
}
