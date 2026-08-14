using Aconcagua.Services;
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

namespace Aconcagua.Views {
    /// <summary>
    /// Interaction logic for LoginWindow.xaml
    /// </summary>
    public partial class LoginWindow : Window {

        private readonly IAuthService _authService;

        public LoginWindow(IAuthService authService) {
            InitializeComponent();
            _authService = authService;
        }

        private async void BtnLogin_Click(object sender, RoutedEventArgs e) {
            TxtError.Visibility = Visibility.Collapsed;
            BtnLogin.IsEnabled = false;

            string email = TxtEmail.Text.Trim();
            string password = TxtPassword.Password;

            if (string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password)) {
                ShowError("Ingresa tu correo y contraseña.");
                BtnLogin.IsEnabled = true;
                return;
            }

            bool success = await _authService.LoginAsync(email, password);

            if (success) {
                DialogResult = true;
            } else {
                ShowError("Credenciales inválidas.");
                BtnLogin.IsEnabled = true;
            }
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
