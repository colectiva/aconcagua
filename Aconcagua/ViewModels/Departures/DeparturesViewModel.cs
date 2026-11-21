using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Net;
using System.Linq;
using System.Runtime.CompilerServices;
using System.Threading.Tasks;
using System.Windows.Input;

namespace Aconcagua.ViewModels.Departures {
    public class DeparturesViewModel : INotifyPropertyChanged {
        private readonly BranchService _branchService;
        private readonly RouteService _routeService;
        private readonly DailyOperationService _dailyOperationService;

        private DateTime _selectedDate = DateTime.Today;
        private ObservableCollection<Departure> _departures = new();
        private Departure? _selectedDeparture;

        // Campos para el formulario de emisión de DailyOperation
        private OperationStatus? _forcedStatus;
        private Route? _forcedRoute;
        private string _manualMessage = string.Empty;
        private bool _isBusy;
        private string _operationFeedback = string.Empty;
        private bool _isOperationFeedbackError;

        public DeparturesViewModel(BranchService branchService, RouteService routeService, DailyOperationService dailyOperationService) {
            _branchService = branchService;
            _routeService = routeService;
            _dailyOperationService = dailyOperationService;

            // Comandos
            LoadDeparturesCommand = new RelayCommand(async () => await LoadDeparturesAsync());
            EmitOperationCommand = new RelayCommand(async () => await EmitOperationAsync(), () => CanEmitOperation);
            DeleteOperationCommand = new RelayCommand(async () => await DeleteOperationAsync(), () => CanDeleteOperation);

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
            set {
                if (SetProperty(ref _departures, value))
                    NotifyDepartureSummaryChanged();
            }
        }

        public Departure? SelectedDeparture {
            get => _selectedDeparture;
            set {
                if (SetProperty(ref _selectedDeparture, value)) {
                    LoadSelectedDepartureForm();
                    OperationFeedback = string.Empty;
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

        public OperationStatus? ForcedStatus {
            get => _forcedStatus;
            set {
                if (SetProperty(ref _forcedStatus, value))
                    RefreshCommandStates();
            }
        }

        public string OperationFeedback {
            get => _operationFeedback;
            private set => SetProperty(ref _operationFeedback, value);
        }

        public bool IsOperationFeedbackError {
            get => _isOperationFeedbackError;
            private set => SetProperty(ref _isOperationFeedbackError, value);
        }

        public int DepartureCount => Departures.Count;
        public int DelayedDepartureCount => Departures.Count(x => x.Operation?.ForcedStatus == OperationStatus.DELAYED);
        public int CancelledDepartureCount => Departures.Count(x => x.Operation?.ForcedStatus == OperationStatus.CANCELLED);
        public bool HasDepartures => Departures.Count > 0;
        public bool IsEmpty => !IsBusy && !HasDepartures;

        public Route? ForcedRoute {
            get => _forcedRoute;
            set {
                if (SetProperty(ref _forcedRoute, value))
                    RefreshCommandStates();
            }
        }

        public string ManualMessage {
            get => _manualMessage;
            set {
                if (SetProperty(ref _manualMessage, value))
                    RefreshCommandStates();
            }
        }

        public bool IsBusy {
            get => _isBusy;
            set {
                if (SetProperty(ref _isBusy, value)) {
                    RefreshCommandStates();
                    OnPropertyChanged(nameof(IsEmpty));
                }
            }
        }

        #endregion

        #region Commands & Validations

        public ICommand LoadDeparturesCommand { get; }
        public ICommand EmitOperationCommand { get; }
        public ICommand DeleteOperationCommand { get; }

        public bool CanEmitOperation => !IsBusy && SelectedDeparture != null &&
            (ForcedStatus.HasValue || ForcedRoute != null || !string.IsNullOrWhiteSpace(ManualMessage));
        public bool CanDeleteOperation => !IsBusy && SelectedDeparture?.Operation != null;

        private void RefreshCommandStates() {
            (EmitOperationCommand as RelayCommand)?.RaiseCanExecuteChanged();
            (DeleteOperationCommand as RelayCommand)?.RaiseCanExecuteChanged();
            OnPropertyChanged(nameof(CanEmitOperation));
            OnPropertyChanged(nameof(CanDeleteOperation));
        }

        private void NotifyDepartureSummaryChanged() {
            OnPropertyChanged(nameof(DepartureCount));
            OnPropertyChanged(nameof(DelayedDepartureCount));
            OnPropertyChanged(nameof(CancelledDepartureCount));
            OnPropertyChanged(nameof(HasDepartures));
            OnPropertyChanged(nameof(IsEmpty));
        }

        private void SetOperationFeedback(string message, bool isError = false) {
            OperationFeedback = message;
            IsOperationFeedbackError = isError;
        }

        #endregion

        #region Async Actions

        public async Task LoadDeparturesAsync() {
            IsBusy = true;
            SetOperationFeedback(string.Empty);
            Departures.Clear();
            NotifyDepartureSummaryChanged();
            SelectedDeparture = null;

            char dayCode = GetDayCode(SelectedDate);

            try {
                await _branchService
                    .FindDepartures(dayCode, SelectedDate)
                    .Ok(list => {
                        Departures = new ObservableCollection<Departure>(list);
                    })
                    .FatalError(error => SetOperationFeedback($"No se pudieron cargar los recorridos: {error.Message ?? error.Error ?? "Error desconocido"}", true))
                    .RunAsync();
            } finally {
                IsBusy = false;
                OnPropertyChanged(nameof(IsEmpty));
            }
        }

        public async Task EmitOperationAsync() {
            var departure = SelectedDeparture;
            if (departure == null || !CanEmitOperation) return;

            IsBusy = true;
            SetOperationFeedback(string.Empty);

            var dto = new DailyOperationCreationDto {
                Branch = _branchService.URIFrom(departure.Branch.Id),
                ForcedRoute = ForcedRoute != null ? _routeService.ToURI(ForcedRoute.Id) : null,
                ForcedStatus = ForcedStatus,
                OperationDate = DateOnly.FromDateTime(SelectedDate),
                ManualMessage = ManualMessage
            };

            try {
                await _dailyOperationService.Emit(dto)
                    .Ok(createdOp => {
                        departure.Operation = createdOp;
                        RefreshDeparture(departure);
                        OnPropertyChanged(nameof(SelectedDeparture));
                        NotifyDepartureSummaryChanged();
                        SetOperationFeedback($"Se guardó el estado de «{departure.Branch.Name}».");
                    })
                    .NoContent(_ => SetOperationFeedback("El servidor aceptó el cambio, pero no devolvió el recorrido creado. Actualizá la lista para verificar el estado.", true))
                    .Error(error => SetOperationFeedback(error.Message ?? string.Join(" ", error.Errors?.SelectMany(x => x.Value) ?? Array.Empty<string>()), true))
                    .FatalError(error => SetOperationFeedback($"No se pudo guardar el estado: {error.Message ?? error.Error ?? "Error desconocido"}", true))
                    .RunAsync();
            } finally {
                IsBusy = false;
            }
        }

        public async Task DeleteOperationAsync() {
            var departure = SelectedDeparture;
            if (departure?.Operation == null) return;

            IsBusy = true;
            SetOperationFeedback(string.Empty);
            int operationId = departure.Operation.Id;

            try {
                await _dailyOperationService.Delete(operationId)
                    .ExpectNoContent()
                    .NoContent(_ => {
                        departure.Operation = null;
                        RefreshDeparture(departure);
                        LoadSelectedDepartureForm();
                        OnPropertyChanged(nameof(SelectedDeparture));
                        NotifyDepartureSummaryChanged();
                        SetOperationFeedback($"Se eliminó el estado de «{departure.Branch.Name}».");
                    })
                    .FatalError(error => SetOperationFeedback($"No se pudo eliminar el estado: {error.Message ?? error.Error ?? "Error desconocido"}", true))
                    .Error(error => SetOperationFeedback(error.Message ?? "El servidor rechazó la eliminación.", true))
                    .RunAsync();
            } finally {
                IsBusy = false;
            }
        }

        #endregion

        #region Helpers

        private void LoadSelectedDepartureForm() {
            if (SelectedDeparture?.Operation != null) {
                ForcedStatus = SelectedDeparture.Operation?.ForcedStatus;
                ForcedRoute = SelectedDeparture.Operation.ForcedRoute;
                ManualMessage = SelectedDeparture.Operation.ManualMessage;
            } else {
                ForcedStatus = null;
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