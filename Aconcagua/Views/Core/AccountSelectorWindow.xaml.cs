using Aconcagua.Core.App;
using Aconcagua.Core.Network;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Input;

namespace Aconcagua.Views {
    public partial class AccountSelectorWindow : Window {
        private readonly AuthService _authService;
        private readonly CredentialManager _credentialManager;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public AccountSelectorWindow() {
            InitializeComponent();
            _authService = Aconcagua.App.ServiceProvider.GetService<AuthService>()!;
            _credentialManager = new CredentialManager();
            CargarCuentas();
        }

        private void CargarCuentas() {
            var accounts = _credentialManager.LoadAccounts();
            LstAccounts.ItemsSource = accounts;
        }

        private async void LstAccounts_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
            if (LstAccounts.SelectedItem is SavedAccount selected) {

                await tq.RunTaskAsync($"Autenticando como {selected.Email}@{selected.BaseUrl}", async (p, t) => {
                    this.IsEnabled = false;

                    await _authService
                        .Login(selected.Email, selected.Password, selected.BaseUrl)
                        .Ok(data => {
                            DialogResult = true;
                        }).WithCancellation(t).ReportProgress(p)
                        .FatalError(err => {
                            IsEnabled = true;
                            ErrorHandler.Detailed(HttpErrorTemplate.Default())(err);
                        })
                        .RunAsync();
                });
            }
        }

        private void BtnNewLogin_Click(object sender, RoutedEventArgs e) {
            var loginWindow = new LoginWindow() { Owner = this };
            if (loginWindow.ShowDialog() == true) {
                DialogResult = true; 
            } else {
                CargarCuentas();
            }
        }
    }
}