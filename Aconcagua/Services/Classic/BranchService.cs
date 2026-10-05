using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface BranchService {
        string URIFrom(int id);
        ApiRequest<SpringPageRes<EmbeddedBranch>, Page<Branch>> Page(int page, int size);
        ApiRequest<SpringRes<EmbeddedBranch>, List<Branch>> FindByDay(char day);
        ApiRequest<List<DepartureDto>, List<Departure>> FindDepartures(char day, DateTime time);
        ApiRequest<BranchDto, Branch> Find(int id);
        ApiRequest<BranchDto, Branch> CreateFromDock(BranchRequestFromDockDto dto);
        ApiRequest<BranchDto, Branch> Update(int id, BranchRequestFromDockDto dto);
        ApiRequest<BranchDto, Branch> Delete(int id);
    }
}
