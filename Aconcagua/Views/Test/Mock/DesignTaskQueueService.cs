using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.Text;

namespace Aconcagua.Views.Test.Mock {
    public class DesignTaskQueueService {
        public ObservableCollection<TaskInfo> ActiveTasks { get; } = new();

        public DesignTaskQueueService() {
            ActiveTasks.Add(new TaskInfo { Description = "Descargando nodos...", Progress = 45 });
            ActiveTasks.Add(new TaskInfo { Description = "Sincronizando base de datos...", Progress = 85 });
        }
    }
}
