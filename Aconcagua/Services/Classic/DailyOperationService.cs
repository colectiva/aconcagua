using Aconcagua.Models.Api;
using Aconcagua.Models.Classic;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Classic {
    public interface DailyOperationService {
        ApiRequest<DailyOperationDto, DailyOperation> Emit(DailyOperationCreationDto dto);
        ApiRequest<DailyOperationDto, DailyOperation> Delete(int id);
    }
}
