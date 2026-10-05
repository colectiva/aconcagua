using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;

namespace Aconcagua.ViewModels.Branches {
    internal class BranchViewModel : INotifyPropertyChanged {
        private readonly BranchService _branchService;
        private readonly RouteService _routeService;
        private readonly TaskQueueService tq;

        private Branch? _branch;
        private bool _isLoading;
        private string? _error;

        public event PropertyChangedEventHandler? PropertyChanged;

        public int BranchId { get; set; }

        public Branch? Branch {
            get => _branch;
            private set {
                if (_branch != value) {
                    _branch = value;
                    OnPropertyChanged();
                }
            }
        }

        public ObservableCollection<Route> Routes { get; }
            = new ObservableCollection<Route>();

        public bool IsLoading {
            get => _isLoading;
            private set {
                if (_isLoading != value) {
                    _isLoading = value;
                    OnPropertyChanged();
                }
            }
        }

        public string? Error {
            get => _error;
            private set {
                if (_error != value) {
                    _error = value;
                    OnPropertyChanged();
                }
            }
        }

        public BranchViewModel(int branchId) {
            _branchService = Aconcagua.App.ServiceProvider.GetService<BranchService>()!;
            tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
            _routeService = Aconcagua.App.ServiceProvider.GetService<RouteService>()!;
            this.BranchId = branchId;
        }

        public async Task LoadAsync() {
            await tq.RunTaskAsync("Cargando datos", async (p, t) => {
                await _branchService.Find(BranchId)
                    .Ok(data => {
                        Branch = data;
                    })
                    .RunAsync();
            });
            await tq.RunTaskAsync("Cargando rutas", async (p, t) => {
                await _routeService.FindByBranch(BranchId)
                    .Ok(data => {
                        Routes.Clear();
                        if (data != null) {
                            foreach (var route in data) {
                                Routes.Add(route);
                            }
                        }
                    })
                    .RunAsync();
            });
        }

        public void Clear() {
            Routes.Clear();
        }

        protected void OnPropertyChanged(
            [CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(
                this,
                new PropertyChangedEventArgs(propertyName));
        }
    }
}
