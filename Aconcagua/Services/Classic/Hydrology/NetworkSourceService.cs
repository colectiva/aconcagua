using Aconcagua.Models.Api;
using Aconcagua.Models.Classic.Hydrology;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic.Hydrology {
    public interface NetworkSourceService {
        ApiRequest<SpringPageRes<EmbeddedNetworkSource>, Page<NetworkSource>> Search();
        ApiRequest<NetworkSource, NetworkSource> FindById(long id);
    }
}
