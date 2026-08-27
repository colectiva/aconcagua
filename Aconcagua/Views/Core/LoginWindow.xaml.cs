using Aconcagua.Core.App;
using Aconcagua.Core.Network;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views {
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window {
        private readonly AuthService _authService;
        private readonly CredentialManager _credentialManager;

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
            string baseUrl = TxtBaseUrl.Text.Trim(); // <-- Nueva URL

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password) || string.IsNullOrEmpty(baseUrl)) {
                ShowError("Completa todos los campos.");
                BtnLogin.IsEnabled = true;
                return;
            }
            _authService.SetBaseUrl(baseUrl);

            // IMPORTANTE: Aquí debes inyectar o configurar la nueva `baseUrl` 
            // en tu AuthService / HttpClient antes de hacer el LoginAsync.
            // _authService.SetBaseUrl(baseUrl); 

            await _authService
                .Login(email, password, baseUrl)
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
