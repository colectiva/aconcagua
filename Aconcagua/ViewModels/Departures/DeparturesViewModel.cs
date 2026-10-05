using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using System;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;
using System;
using System.Linq;
using System.Threading.Tasks;

namespace Aconcagua.ViewModels.Departures {
    public class DeparturesViewModel : INotifyPropertyChanged {
        private readonly BranchService _branchService;
        private readonly RouteService _routeService;
        private readonly DailyOperationService _dailyOperationService;

        private DateTime _selectedDate = DateTime.Today;
        private ObservableCollection<Departure> _departures = new();
        private Departure? _selectedDeparture;

        // Campos para el formulario de emisión de DailyOperation
        private OperationStatus _forcedStatus;
        private Route? _forcedRoute;
        private string _manualMessage = string.Empty;
        private bool _isBusy;

        public DeparturesViewModel(BranchService branchService, RouteService routeService, DailyOperationService dailyOperationService) {
            _branchService = branchService;
            _routeService = routeService;
            _dailyOperationService = dailyOperationService;

            // Comandos
            LoadDeparturesCommand = new RelayCommand(async () => await LoadDeparturesAsync());
            EmitOperationCommand = new RelayCommand(async () => await EmitOperationAsync(), () => CanEmitOperation);
            DeleteOperationCommand = new RelayCommand(async () => await DeleteOperationAsync(), () => CanDeleteOperation);

            // Cargar datos iniciales
            _ = LoadDeparturesAsync();
        }

        #region Observables Properties

        public DateTime SelectedDate {
            get => _selectedDate;
            set {
                if (SetProperty(ref _selectedDate, value)) {
                    _ = LoadDeparturesAsync();
                }
            }
        }

        public ObservableCollection<Departure> Departures {
            get => _departures;
            set => SetProperty(ref _departures, value);
        }

        public Departure? SelectedDeparture {
            get => _selectedDeparture;
            set {
                if (SetProperty(ref _selectedDeparture, value)) {
                    LoadSelectedDepartureForm();
                    RefreshCommandStates();
                }
            }
        }

        public void RefreshDeparture(Departure departure) {
            int index = Departures.IndexOf(departure);

            if (index < 0)
                return;

            Departures[index] = departure;
        }

        public OperationStatus ForcedStatus {
            get => _forcedStatus;
            set {
                if (SetProperty(ref _forcedStatus, value))
                    RefreshCommandStates();
            }
        }

        public Route? ForcedRoute {
            get => _forcedRoute;
            set => SetProperty(ref _forcedRoute, value);
        }

        public string ManualMessage {
            get => _manualMessage;
            set => SetProperty(ref _manualMessage, value);
        }

        public bool IsBusy {
            get => _isBusy;
            set {
                if (SetProperty(ref _isBusy, value))
                    RefreshCommandStates();
            }
        }

        #endregion

        #region Commands & Validations

        public ICommand LoadDeparturesCommand { get; }
        public ICommand EmitOperationCommand { get; }
        public ICommand DeleteOperationCommand { get; }

        public bool CanEmitOperation => !IsBusy && SelectedDeparture != null;
        public bool CanDeleteOperation => !IsBusy && SelectedDeparture?.Operation != null;

        private void RefreshCommandStates() {
            (EmitOperationCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteOperationCommand as RelayCommand)?.RaiseCanExecuteChanged();
        }

        #endregion

        #region Async Actions

        public async Task LoadDeparturesAsync() {
            IsBusy = true;
            Departures.Clear();
            SelectedDeparture = null;

            char dayCode = GetDayCode(SelectedDate);

            await _branchService
                .FindDepartures(dayCode, SelectedDate)
                .Ok(list => {
                    Departures = new ObservableCollection<Departure>(list);
                })
                .RunAsync();

            IsBusy = false;
        }

        public async Task EmitOperationAsync() {
            if (SelectedDeparture == null) return;
            if (ForcedRoute == null) return;

            IsBusy = true;

            var dto = new DailyOperationCreationDto {
                Branch = _branchService.URIFrom(SelectedDeparture.Branch.Id),
                ForcedRoute = _routeService.ToURI(ForcedRoute.Id),
                ForcedStatus = ForcedStatus,
                OperationDate = DateOnly.FromDateTime(SelectedDate),
                ManualMessage = ManualMessage
            };

            await _dailyOperationService.Emit(dto)
                .Ok(createdOp => {
                    var x = SelectedDeparture;
                    x.Operation = createdOp;
                    SelectedDeparture = x;
                    OnPropertyChanged(nameof(SelectedDeparture));
                    RefreshCommandStates();
                })
                .RunAsync();

            IsBusy = false;
        }

        public async Task DeleteOperationAsync() {
            if (SelectedDeparture?.Operation == null) return;

            IsBusy = true;
            int operationId = SelectedDeparture.Operation.Id;

            await _dailyOperationService.Delete(operationId)
                .Ok(_ => {
                    SelectedDeparture.Operation = null;
                    LoadSelectedDepartureForm();
                    OnPropertyChanged(nameof(SelectedDeparture));
                    RefreshCommandStates();
                })
                .RunAsync();

            IsBusy = false;
        }

        #endregion

        #region Helpers

        private void LoadSelectedDepartureForm() {
            if (SelectedDeparture?.Operation != null) {
                ForcedStatus = SelectedDeparture.Operation?.ForcedStatus ?? OperationStatus.CONFIRMED;
                ForcedRoute = SelectedDeparture.Operation.ForcedRoute;
                ManualMessage = SelectedDeparture.Operation.ManualMessage;
            } else {
                ForcedStatus = OperationStatus.CONFIRMED;
                ForcedRoute = null;
                ManualMessage = string.Empty;
            }
        }

        private char GetDayCode(DateTime date) => date.DayOfWeek switch {
            DayOfWeek.Monday => 'L',
            DayOfWeek.Tuesday => 'M',
            DayOfWeek.Wednesday => 'X',
            DayOfWeek.Thursday => 'J',
            DayOfWeek.Friday => 'V',
            DayOfWeek.Saturday => 'S',
            DayOfWeek.Sunday => 'D',
            _ => 'L'
        };

        #endregion

        #region INotifyPropertyChanged

        public event PropertyChangedEventHandler? PropertyChanged;

        protected bool SetProperty<T>(ref T storage, T value, [CallerMemberName] string? propertyName = null) {
            if (Equals(storage, value)) return false;
            storage = value;
            OnPropertyChanged(propertyName);
            return true;
        }

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        #endregion
    }
}