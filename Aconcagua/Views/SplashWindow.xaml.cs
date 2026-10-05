using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Reflection;
using System.Threading.Tasks;
using System.Windows;

namespace Aconcagua.Views {
    public partial class SplashWindow : Window {
        private readonly AuthService _authService;
        private readonly CredentialManager _credentialManager;

        public SplashWindow() {
            InitializeComponent();

            _authService =
                Aconcagua.App.ServiceProvider
                    .GetRequiredService<AuthService>();

            _credentialManager = new CredentialManager();

            Loaded += SplashWindow_Loaded;
        }

        private async void SplashWindow_Loaded(
            object sender,
            RoutedEventArgs e) {
            await StartApplicationAsync();
            var version = Assembly.GetExecutingAssembly().GetName().Version;
            VersionText.Text = $"Versión {version.Major}.{version.Minor}.{version.Build} Ensaimada";
        }

        private async Task StartApplicationAsync() {
            var account = _credentialManager.GetLastAccount();

            // No hay ninguna cuenta guardada
            if (account == null) {
                TxtStatus.Text = "No hay ninguna cuenta guardada.";
                OpenAccountSelector();
                return;
            }

            TxtStatus.Text =
                $"Iniciando sesión como {account.Email}...";

            await TryLogin(account)
                .Ok(res => {
                    TxtStatus.Text = $"Sesión iniciada como {account.Email}.";
                    OpenMainWindow();
                })
                .Error(err => {
                    TxtStatus.Text = "No se inició sesión.";
                    OpenAccountSelector();
                })
                .FatalError(err => {
                    ErrorHandler.Detailed()(err);
                    TxtStatus.Text = "No se inició sesión.";
                    OpenAccountSelector();
                })
                .RunAsync();

        }

        private ApiRequest<LoginResponse, LoginResponse> TryLogin(SavedAccount account) {
                string password =
                    _credentialManager.GetPassword(account);

            return _authService
                .Login(
                    account.Email,
                    password,
                    account.BaseUrl);
        }

        private void OpenMainWindow() {
            var mainWindow = Aconcagua.App.ServiceProvider.GetService<MainWindow>()!;

            Application.Current.MainWindow = mainWindow;

            mainWindow.Show();

            Close();
        }

        private void OpenAccountSelector() {
            var selector = new AccountSelectorWindow();

            Application.Current.MainWindow = selector;

            bool? result = selector.ShowDialog();

            if (result == true) {
                OpenMainWindow();
            } else {
                Application.Current.Shutdown();
            }
        }
    }
}