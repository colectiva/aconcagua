using Aconcagua.Models.Api;
using Aconcagua.Models.Api.Security;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Services.Api {
    public interface BackupService {

        ApiRequest<List<Backup>, List<Backup>> GetBackups();
        ApiRequest<BackupMessage, BackupMessage> CreateBackup();
        ApiRequest<object, object> Download(string filename);

    }
}
