using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;

namespace Aconcagua.Services.Classic {
    public interface CompanyService {
        ApiRequest<SpringPageRes<EmbeddedCompanies>, Page<Company>> SpringList();
    }
}
