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

namespace Aconcagua.ViewModels.Branches {
    public class BranchCreationViewModel : INotifyPropertyChanged {
        private readonly BranchService branchService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        private string _itineraryText = "N/A";

        private Itinerary _itinerary;
        public string ItineraryText {
            get => _itineraryText;
            set { _itineraryText = value; OnPropertyChanged(); }
        }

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

        private TimeSpan _startTime = TimeSpan.Zero;
        public TimeSpan StartTime {
            get => _startTime;
            set { _startTime = value; OnPropertyChanged(); }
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
                if(value != null) this.StartTime = value.DepartureTime.ToTimeSpan();
                OnPropertyChanged();
                CommandManager.InvalidateRequerySuggested();
            }
        }

        private Dock? _selectedDock;
        public Dock? SelectedDock {
            get => _selectedDock;
            set {
                _selectedDock = value;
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
        public event EventHandler<Branch>? OnSuccess;

        public BranchCreationViewModel(Dock dock, BranchService branchService) {
            this.branchService = branchService;
            if (dock != null) {
                this._selectedDock = dock;
                ItineraryText = $"Muelle: {dock.Name} (ID {dock.Id})";
            }

            CreateCommand = new AsyncRelayCommand(ExecuteCreate, CanExecuteCreate);
        }

        private bool CanExecuteCreate() {
            return SelectedCompany != null && !IsSaving;
        }

        private async Task ExecuteCreate() {
            this.IsSaving = true;
            var request = new BranchRequestFromDockDto() {
                Name = this.Name,
                Availability = this.Availability.ToString(),
                DepartureDock = this.SelectedDock!.Id,
                CompanyId = this.SelectedCompany!.Id,
                DepartureTime = TimeOnly.FromTimeSpan(this.StartTime)

            };
            await tq.RunTaskAsync("Creando ramal", async (p, t) => {
                await branchService
                    .CreateFromDock(request)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(async (data) => {
                        OnSuccess?.Invoke(this, data);
                    })
                    .RunAsync();            
            });
            this.IsSaving = false;
        }
    }

    public class AsyncRelayCommand : ICommand {
        private readonly Func<Task> _execute;
        private readonly Func<bool>? _canExecute;
        private bool _isExecuting;

        public event EventHandler? CanExecuteChanged {
            add => CommandManager.RequerySuggested += value;
            remove => CommandManager.RequerySuggested -= value;
        }

        public AsyncRelayCommand(Func<Task> execute, Func<bool>? canExecute = null) {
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
