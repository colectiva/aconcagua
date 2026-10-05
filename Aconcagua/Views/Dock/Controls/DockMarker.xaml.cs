using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using Aconcagua.Views.Dock;
using Aconcagua.Views.Shared.Converters;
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

    public partial class DockMarker : UserControl {

        public Models.Classic.Dock DockData { get; private set; }

        public event EventHandler<Models.Classic.Dock> OnCalculateTripRequested;
        public event EventHandler<Models.Classic.Dock> OnDockLeftClicked;
        public event EventHandler<Models.Classic.Dock> OnEditRequested;
        public event EventHandler<Models.Classic.Dock> OnDeleteRequested;
        public event EventHandler<Models.Classic.Dock> OnManageStopoversRequested;
        public event EventHandler<Models.Classic.Dock> OnItineraryCreationRequested;
        public event EventHandler<Models.Classic.Dock> OnBranchCreationRequested;
        public event EventHandler<Models.Classic.Dock> OnManageSchedulesRequested;
        private bool isFirstStopover = false;
        private readonly Dictionary<int, Stopover> _stopovers = new();
        private readonly Dictionary<int, Schedule> _schedules = new();


        public DockMarker(Models.Classic.Dock dock) {
            InitializeComponent();
            DockData = dock;
            TxtName.Text = dock.Name;
            Dot.Stroke = DockTypeColorConverter.ConvertType(dock.Type);
            MenuId.Header = $"Id: {dock.Id}";
            MenuTitle.Header = dock.Name;
            if (System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) {
                StopoversList.Visibility = Visibility.Visible;
                StopoversList.ItemsSource = new List<string> { "00:34:00", "01:15:00" };

                SchedulesList.Visibility = Visibility.Visible;
                SchedulesList.ItemsSource = new List<string> { "10:30", "14:45" };
            }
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

        private void MenuManageStopovers_Click(object sender, RoutedEventArgs e) {
            OnManageStopoversRequested?.Invoke(this, DockData);
        }

        private void UserControl_MouseEnter(object sender, MouseEventArgs e) {
        }

        private void UserControl_MouseLeave(object sender, MouseEventArgs e) {
        }

        private void UserControl_MouseDown(object sender, MouseButtonEventArgs e) {
            if (e.LeftButton == MouseButtonState.Pressed) {
                OnDockLeftClicked?.Invoke(this, DockData);
            }
        }

        private void MenuEdit_Click(object sender, RoutedEventArgs e) {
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

        private void CreateBranch_Click(object sender, RoutedEventArgs e) {
            OnBranchCreationRequested?.Invoke(this, DockData);
        }
    }
}
