using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services {
    public interface IDockService {
        Task<List<Dock>> GetDocksAsync();
    }
}
