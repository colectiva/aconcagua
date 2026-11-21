using Aconcagua.Core.App;
using Aconcagua.Core.Network;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Security {
    public partial class UserCreationWindow : Window {
        private readonly SecurityService _securityService = Aconcagua.App.ServiceProvider.GetRequiredService<SecurityService>();
        private readonly TaskQueueService _taskQueue = Aconcagua.App.ServiceProvider.GetRequiredService<TaskQueueService>();
        public string? CreatedUsername { get; private set; }

        public UserCreationWindow() {
            InitializeComponent();
        }

        private async void Register_Click(object sender, RoutedEventArgs e) {
            var username = UsernameTextBox.Text.Trim();
            var password = PasswordBox.Password;
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password)) {
                MessageBox.Show(this, "Ingresá un usuario y una clave.", "Nuevo usuario", MessageBoxButton.OK, MessageBoxImage.Warning);
                return;
            }

            IsEnabled = false;
            var succeeded = false;
            await _taskQueue.RunTaskAsync("Registrando usuario", async (progress, cancellationToken) => {
                await _securityService
                    .SignUp(username, password)
                    .WithCancellation(cancellationToken)
                    .ReportProgress(progress)
                    .NoContent(_ => succeeded = true)
                    .Ok(_ => succeeded = true)
                    .Error(error => {
                        IsEnabled = true;
                        MessageBox.Show(this, error.Message ?? "No se pudo registrar el usuario.", "Nuevo usuario", MessageBoxButton.OK, MessageBoxImage.Warning);
                    })
                    .FatalError(error => {
                        IsEnabled = true;
                        ErrorHandler.Detailed(HttpErrorTemplate.Default())(error);
                    })
                    .RunAsync();
            });

            if (succeeded) {
                CreatedUsername = username;
                DialogResult = true;
            } else {
                IsEnabled = true;
            }
        }
    }
}
