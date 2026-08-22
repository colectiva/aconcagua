using Aconcagua.Helpers;
using Aconcagua.Services;
using System.Buffers.Text;
using System.Windows;
using System.Windows.Input;

namespace Aconcagua.Views {
    public partial class AccountSelectorWindow : Window {
        private readonly AuthService _authService;
        private readonly CredentialManager _credentialManager;

        public AccountSelectorWindow(AuthService authService) {
            InitializeComponent();
            _authService = authService;
            _credentialManager = new CredentialManager();
            CargarCuentas();
        }

        private void CargarCuentas() {
            var accounts = _credentialManager.LoadAccounts();
            LstAccounts.ItemsSource = accounts;
        }

        private async void LstAccounts_MouseDoubleClick(object sender, MouseButtonEventArgs e) {
            if (LstAccounts.SelectedItem is SavedAccount selected) {
                // Aquí deberías configurar tu HttpClient/Servicios para usar 'selected.BaseUrl' antes de loguear

                this.IsEnabled = false;

                await _authService
                    .Login(selected.Email, selected.Password, selected.BaseUrl)
                    .Ok(data => {
                        DialogResult = true;
                    })
                    .FatalError(err => {
                        IsEnabled = true;
                        ErrorHandler.Detailed(HttpErrorTemplate.Default())(err);
                    })
                    .RunAsync();

                /*
                bool success = await _authService.LoginAsync(selected.Email, selected.Password, selected.BaseUrl);

                if (success) {
                    DialogResult = true;
                } else {
                    MessageBox.Show("Error al iniciar sesión con las credenciales guardadas.", "Error", MessageBoxButton.OK, MessageBoxImage.Error);
                    this.IsEnabled = true;
                } //*/
            }
        }

        private void BtnNewLogin_Click(object sender, RoutedEventArgs e) {
            var loginWindow = new LoginWindow(_authService) { Owner = this };
            if (loginWindow.ShowDialog() == true) {
                DialogResult = true; // Si se loguea exitosamente en la ventana nueva, cerramos esta también
            } else {
                CargarCuentas(); // Por si guardó una cuenta pero canceló luego
            }
        }
    }
}