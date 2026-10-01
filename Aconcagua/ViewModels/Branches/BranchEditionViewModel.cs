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
    public class BranchEditionViewModel : INotifyPropertyChanged {
        private readonly BranchService branchService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public event PropertyChangedEventHandler? PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string? name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));

        public Branch file { get; set; }


        private string _name = "";
        public string Name {
            get => _name;
            set { _name = value; OnPropertyChanged(); }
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

        public BranchEditionViewModel() {
            this.branchService = Aconcagua.App.ServiceProvider.GetService<BranchService>()!;
            CreateCommand = new AsyncRelayCommand(ExecuteCreate, CanExecuteCreate);
        }

        public BranchEditionViewModel(int id) : this() {
            Load(id);
        }

        public BranchEditionViewModel(Branch data) : this() {
            this.file = data;
            UpdateUI();
        }


        public async Task Load(int id) {
            await tq.RunTaskAsync("Descargando información sobre el ramal", async (p, t) => {
                await branchService
                    .Find(id)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(x => {
                        this.file = x;
                        UpdateUI();
                    })
                    .RunAsync();
            });

        }

        public void UpdateUI() {
            if (this.file == null) { return; }
            Name = file.Name;
            Availability = file.Availability;
            SelectedCompany = file.Company;
            CommandManager.InvalidateRequerySuggested();
        }

        private bool CanExecuteCreate() {
            return SelectedCompany != null && !IsSaving;
        }

        private async Task ExecuteCreate() {
            this.IsSaving = true;
            var request = new BranchRequestFromDockDto() {
                Name = Name,
                Availability = Availability.ToString(),
                CompanyId = SelectedCompany!.Id,
                DepartureDock = file.DepartureDock.Id,
                DepartureTime = file.DepartureTime
            };
            await tq.RunTaskAsync("Actualizando el ramal", async (p, t) => {
                await branchService
                    .Update(file.Id, request)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(data => {
                        OnSuccess?.Invoke(this, data);
                    })
                    .RunAsync();
            });
            this.IsSaving = false;
        }
    }
}
