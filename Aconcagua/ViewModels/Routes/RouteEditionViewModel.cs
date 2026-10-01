using Aconcagua.Models.Classic;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows.Input;

namespace Aconcagua.ViewModels.Routes {
    public class RouteEditionViewModel : INotifyPropertyChanged {
        private readonly RouteService routeService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public Route route { get; set; }


        private string _name = "";
        public string Name {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
        }

        private string _description = "";
        public string Description {
            get => _description;
            set { _description = value; OnPropertyChanged(); }
        }

        private bool _isOriginal = false;
        public bool IsOriginal {
            get => _isOriginal;
            set { _isOriginal = value; OnPropertyChanged(); }
        }
        private Availability _availability = new Availability();
        public Availability Availability {
            get => _availability;
            set { _availability = value; OnPropertyChanged(); }
        }

        private Company? _selectedCompany;
        public Company? SelectedCompany {
            get => _selectedCompany;
            set {
                _selectedCompany = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private Branch? _selectedBranch;
        public Branch? SelectedBranch {
            get => _selectedBranch;
            set {
                _selectedBranch = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private bool _isSaving;
        public bool IsSaving {
            get => _isSaving;
            set {
                _isSaving = value;
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        public ICommand CreateCommand { get; }
        public event EventHandler<Route>? OnSuccess;

        public RouteEditionViewModel() {
            this.routeService = Aconcagua.App.ServiceProvider.GetService<RouteService>()!;
            CreateCommand = new AsyncRelayCommand(ExecuteCreate, CanExecuteCreate);
        }

        public RouteEditionViewModel(int id) : this() {
            Load(id);
        }

        public RouteEditionViewModel(Route data) : this() {
            this.route = data;
            UpdateUI();
        }


        public async Task Load(int id) {
            await tq.RunTaskAsync("Descargando información sobre el recorrido", async (p, t) => {
                await routeService
                    .SpringFind(id)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(x => {
                        this.route = x;
                        UpdateUI();
                    })
                    .RunAsync(); 
            });
            
        }

        public void UpdateUI() {
            if (this.route == null) { return; }
            Name = route.Name;
            Description = route.Description;
            //Availability = route.Availability;
            //SelectedCompany = route.Company;
            SelectedBranch = route.Branch;
            IsOriginal = route.Original;
            CommandManager.InvalidateRequerySuggested();
        }

        private bool CanExecuteCreate() {
            return SelectedBranch != null && !IsSaving;
        }

        private async Task ExecuteCreate() {
            this.IsSaving = true;
            var request = new RouteUpdateRequest(
                _name: Name,
                _description: Description, // Add branch
                itineraryId: route.Itinerary.Id,
                branchId: SelectedBranch?.Id??0
            );
            request.Original = this.IsOriginal;
            await tq.RunTaskAsync("Actualizando el recorrido", async (p, t) => {
                await routeService
                    .SpringUpdate(route.Id, request)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(data => {
                        OnSuccess?.Invoke(this, data);
                    })
                    .RunAsync();
            });
            this.IsSaving = false;
        }
    }

    public class AsyncRelayCommand2 : ICommand {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;

        public event EventHandler? CanExecuteChanged {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public AsyncRelayCommand2(Func<Task> execute, Func<bool>? canExecute = null) {
            _execute = execute;
            _canExecute = canExecute;
        }

        public bool CanExecute(object? parameter) => !_isExecuting && (_canExecute?.Invoke() ?? true);

        public async void Execute(object? parameter) {
            _isExecuting = true;
            try {
                await _execute();
            } finally {
                _isExecuting = false;
            }
        }
    }
}
