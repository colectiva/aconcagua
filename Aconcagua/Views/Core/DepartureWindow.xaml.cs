using Aconcagua.Core.App;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Core {
    /// <summary>
    /// Interaction logic for DepartureWindow.xaml
    /// </summary>
    public partial class DepartureWindow : UserControl {
        private readonly BranchService _branchService;


        public DepartureWindow() {

            InitializeComponent();

            _branchService =
                Aconcagua.App.ServiceProvider.GetRequiredService<BranchService>()!;

        }


        private async void DatePicker_ValueChanged(
            object sender,
            RoutedPropertyChangedEventArgs<object> e) {

            if (DatePicker.Value == null)
                return;

            DateTime date = DatePicker.Value.Value;

            string day = GetDayCode(date);

            LstDepartures.ItemsSource = null;

            await _branchService
                .FindDepartures(day.First(), date)
                .Ok(list => {
                    LstDepartures.ItemsSource = list;
                })
                .RunAsync();
        }


        private string GetDayCode(DateTime date) {

            return date.DayOfWeek switch {

                DayOfWeek.Monday =>
                    "L",

                DayOfWeek.Tuesday =>
                    "M",

                DayOfWeek.Wednesday =>
                    "X",

                DayOfWeek.Thursday =>
                    "J",

                DayOfWeek.Friday =>
                    "V",

                DayOfWeek.Saturday =>
                    "S",

                DayOfWeek.Sunday =>
                    "D",

                _ => throw new ArgumentOutOfRangeException()
            };
        }
        public void OpenLoginModal() {
            var credentialManager = new CredentialManager();
            var savedAccounts = credentialManager.LoadAccounts();

            Window windowToOpen;

            if (savedAccounts.Count > 0) {
                windowToOpen = new AccountSelectorWindow();
            } else {
                windowToOpen = new LoginWindow();
            }

            windowToOpen.Owner = Window.GetWindow(this);

            if (windowToOpen.ShowDialog() == true) {
            }
        }
        private void Window_Loaded(object sender, RoutedEventArgs e) {
            //OpenLoginModal();

            DateTime today = DateTime.Today;

            DatePicker.Minimum = today;
            DatePicker.Maximum = today.AddDays(7);
            DatePicker.Value = today;
        }
    }
}
