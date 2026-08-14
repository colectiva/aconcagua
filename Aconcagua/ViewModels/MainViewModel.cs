using Aconcagua.Models;
using Aconcagua.Services;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Text;

namespace Aconcagua.ViewModels {
    public class MainViewModel : INotifyPropertyChanged {

        private readonly IDockService _dockService;
        public ObservableCollection<Dock> Docks { get; } = new();

        public MainViewModel(IDockService dockService) {
            _dockService = dockService;
        }

        public async Task LoadDocksAsync() {
            var data = await _dockService.GetDocksAsync();
            Docks.Clear();
            foreach (var dock in data) {
                Docks.Add(dock);
            }
        }

        public event PropertyChangedEventHandler PropertyChanged;
    }
}
