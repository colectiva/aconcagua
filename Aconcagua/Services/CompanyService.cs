using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface CompanyService {

        ApiRequest<SpringPageRes<EmbeddedCompanies>, Page<Company>> SpringList();

        [Obsolete]
        Task<List<Company>> List();

    }
}
