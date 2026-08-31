using Aconcagua.Models.Api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Aconcagua.Services.Api.Impl {
    public class TaskQueueServiceImpl : TaskQueueService, INotifyPropertyChanged {
        public ObservableCollection<TaskInfo> ActiveTasks { get; } = new();

        public TaskInfo? CurrentTask => ActiveTasks.LastOrDefault();

        public bool HasTasks => ActiveTasks.Count > 0;

        public TaskQueueServiceImpl() {
            ActiveTasks.CollectionChanged += (s, e) => {
                OnPropertyChanged(nameof(CurrentTask));
                OnPropertyChanged(nameof(HasTasks));
            };
        }

        public async Task RunTaskAsync(string description, Func<IProgress<int>, CancellationToken, Task> action) {
            var taskInfo = new TaskInfo { Description = description };
            System.Windows.Application.Current.Dispatcher.Invoke(() => ActiveTasks.Add(taskInfo));

            var progress = new Progress<int>(percent => taskInfo.Progress = percent);
            try {
                await action(progress, taskInfo.CancellationTokenSource.Token);
            } catch (OperationCanceledException) {
            } finally {
                System.Windows.Application.Current.Dispatcher.Invoke(() => ActiveTasks.Remove(taskInfo));
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

    }
}
