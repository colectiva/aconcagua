using Aconcagua.Core.App;
using Aconcagua.Core.Network;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views {
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window {
        private readonly AuthService _authService;
        private readonly CredentialManager _credentialManager;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public LoginWindow() {
            InitializeComponent();
            _authService = Aconcagua.App.ServiceProvider.GetService<AuthService>()!;
            _credentialManager = new CredentialManager();
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e) {
            TxtError.Visibility = Visibility.Collapsed;
            BtnLogin.IsEnabled = false;

            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password;
            string baseUrl = TxtBaseUrl.Text.Trim();

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(baseUrl)) {
                ShowError("Completa todos los campos.");
                BtnLogin.IsEnabled = true;
                return;
            }

            await tq.RunTaskAsync($"Autenticando como {email}@{baseUrl}", async (p, t) => { 
                _authService.SetBaseUrl(baseUrl);
                await _authService
                    .Login(email, password, baseUrl)
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(data => {
                        if (ChkRemember.IsChecked == true) {
                            _credentialManager.SaveAccount(new SavedAccount {
                                Email = email,
                                Password = password,
                                BaseUrl = baseUrl
                            });
                        }
                        DialogResult = true;
                    })
                    .FatalError(err => {
                        BtnLogin.IsEnabled = true;
                        ErrorHandler.Detailed(HttpErrorTemplate.Default().With(err))(err);
                    })
                    .RunAsync();
            });
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }

        private void ShowError(string message) {
            TxtError.Text = message;
            TxtError.Visibility = Visibility.Visible;
        }
    }
}
