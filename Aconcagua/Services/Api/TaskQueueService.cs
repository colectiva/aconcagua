using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Aconcagua.Services.Api {
    public interface TaskQueueService {

        ObservableCollection<TaskInfo> ActiveTasks { get; }

        Task RunTaskAsync(string description, Func<IProgress<int>, CancellationToken, Task> action);

    }
}
