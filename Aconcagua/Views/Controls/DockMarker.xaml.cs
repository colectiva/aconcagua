using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Dock;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Automation.Provider;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Animation;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Controls {
    /// <summary>
    /// Interaction logic for DockMarker.xaml
    /// </summary>
    public partial class DockMarker : UserControl {

        public Models.Classic.Dock DockData { get; private set; }

        // Evento personalizado que se dispara al hacer clic
        public event EventHandler<Models.Classic.Dock> OnCalculateTripRequested;
        public event EventHandler<Models.Classic.Dock> OnDockLeftClicked;
        public event EventHandler<Models.Classic.Dock> OnEditRequested;
        public event EventHandler<Models.Classic.Dock> OnDeleteRequested;
        public event EventHandler<Models.Classic.Dock> OnManageStopoversRequested;
        public event EventHandler<Models.Classic.Dock> OnItineraryCreationRequested;
        public event EventHandler<Models.Classic.Dock> OnManageSchedulesRequested;
        private bool isFirstStopover = false;
        private readonly Dictionary<int, Stopover> _stopovers = new();
        private readonly Dictionary<int, Schedule> _schedules = new();

        private readonly DockService _dockService;

        public DockMarker(Models.Classic.Dock dock, DockService dockService) {
            InitializeComponent();
            _dockService = dockService;
            DockData = dock;
            TxtName.Text = dock.Name;
            MenuId.Header = $"Id: {dock.Id}";
            MenuTitle.Header = dock.Name;
        }

        public void setFirstStopover() {
            this.isFirstStopover = true;
            this.StartingBadge.Visibility = Visibility.Visible;
        }

        public void AddStopover(Stopover stopover) {
            AddOrUpdateStopover(stopover);
        }

        private void RefreshStopoversUI() {
            if (_stopovers.Count == 0) {
                StopoversList.Visibility = Visibility.Collapsed;
                StopoversList.ItemsSource = null;
                return;
            }

            var displayStrings = new List<string>();
            foreach (var stopover in _stopovers.Values) {
                // Formateamos como string para el ItemsControl del XAML
                displayStrings.Add(stopover.Distance.ToString());
            }

            StopoversList.ItemsSource = displayStrings;
            StopoversList.Visibility = Visibility.Visible;
        }

        public void AddOrUpdateStopover(Stopover stopover) {
            _stopovers[stopover.Id] = stopover;
            RefreshStopoversUI();
        }

        public void RemoveStopover(int stopoverId) {
            if (_stopovers.Remove(stopoverId)) {
                RefreshStopoversUI();
            }
        }

        public void ClearStopovers() {
            this.isFirstStopover = false;
            this.StartingBadge.Visibility = Visibility.Collapsed;
            _stopovers.Clear();
            RefreshStopoversUI();
        }

        public void SetItineraryMode(bool isActive) {
            MenuManageStopovers.Visibility = isActive ? Visibility.Visible : Visibility.Collapsed;
            CreateItinerary.Visibility = isActive ? Visibility.Collapsed : Visibility.Visible;
           // MenuSeparatorStopovers.Visibility = isActive ? Visibility.Visible : Visibility.Collapsed;
        }

        // 3. Evento click del nuevo menú
        private void MenuManageStopovers_Click(object sender, RoutedEventArgs e) {
            OnManageStopoversRequested?.Invoke(this, DockData);
        }

        private void UserControl_MouseEnter(object sender, MouseEventArgs e) {
            //var sb = (Storyboard)FindResource("ExpandAnimation");
            //sb.Begin();
        }

        private void UserControl_MouseLeave(object sender, MouseEventArgs e) {
            //var sb = (Storyboard)FindResource("CollapseAnimation");
            //sb.Begin();
        }

        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e) {
            // Disparar evento de edición si se hace clic con el botón izquierdo
            if (e.LeftButton == MouseButtonState.Pressed) {
                OnDockLeftClicked?.Invoke(this, DockData);
            }
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e) {
            /** Window parentWindow = Window.GetWindow(this);
            var editWindow = new DockEditWindow(DockData, _dockService) {
                Owner = parentWindow,
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            }; **/
            OnEditRequested?.Invoke(this, DockData);
        }

        private void MenuDelete_Click(object sender, RoutedEventArgs e) {
            OnDeleteRequested?.Invoke(this, DockData);
        }

        private void CreateItinerary_Click(object sender, RoutedEventArgs e) {
            OnItineraryCreationRequested?.Invoke(this, DockData);
        }


        public void AddSchedule(Schedule schedule) {
            AddOrUpdateSchedule(schedule);
        }

        public void AddOrUpdateSchedule(Schedule schedule) {
            _schedules[schedule.Id] = schedule;
            RefreshSchedulesUI();
        }

        public void RemoveSchedule(int scheduleId) {
            if (_schedules.Remove(scheduleId)) {
                RefreshSchedulesUI();
            }
        }

        public void ClearSchedules() {
            _schedules.Clear();
            RefreshSchedulesUI();
        }

        private void RefreshSchedulesUI() {
            if (_schedules.Count == 0) {
                SchedulesList.Visibility = Visibility.Collapsed;
                SchedulesList.ItemsSource = null;
                return;
            }

            var displayStrings = new List<string>();
            foreach (var schedule in _schedules.Values) {
                // Muestra la hora formateada
                displayStrings.Add(schedule.Time.ToString("HH:mm"));
            }

            SchedulesList.ItemsSource = displayStrings;
            SchedulesList.Visibility = Visibility.Visible;
        }

        public void SetRouteMode(bool isActive) {
            MenuManageSchedules.Visibility = isActive ? Visibility.Visible : Visibility.Collapsed;
        }
        private void MenuManageSchedules_Click(object sender, RoutedEventArgs e) {
            OnManageSchedulesRequested?.Invoke(this, DockData);
        }


        private void MenuCalculateTrip_Click(object sender, RoutedEventArgs e) {
            OnCalculateTripRequested?.Invoke(this, DockData);
        }

    }
}
