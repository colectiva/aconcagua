using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface CompanyService {
        Task<List<Company>> List();

    }
}
