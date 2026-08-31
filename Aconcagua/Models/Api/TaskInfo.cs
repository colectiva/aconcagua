using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Aconcagua.Models.Api {
    public class TaskInfo : INotifyPropertyChanged {
        private int _progress;
        public string Id { get; } = Guid.NewGuid().ToString();
        public string Description { get; set; }
        public CancellationTokenSource CancellationTokenSource { get; } = new();
        public int Progress {
            get => _progress;
            set { _progress = value; OnPropertyChanged(); }
        }
        public void Cancel() => CancellationTokenSource.Cancel();
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
