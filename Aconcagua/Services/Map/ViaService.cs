using Aconcagua.Models.Api;
using Aconcagua.Models.Map;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Map {
    public interface ViaService {
        ApiRequest<ViaDto, Via> Create(ViaCreationRequest request);
        ApiRequest<ViaDto, Via> FindById(int id);
        ApiRequest<SpringPageRes<EmbeddedVias>, Page<Via>> Page(int page, int size);
        ApiRequest<ViaDto, Via> Update(int id, ViaCreationRequest request);
        ApiRequest<ViaDto, Via> Remove(int id);
    }
}
