using Aconcagua.Core.App;
using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Security {
    public partial class UserListWindow : UserControl {

        private readonly SecurityService securityService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly Paginator<User> paginator = new Paginator<User>(); 

        public UserListWindow() {
            InitializeComponent();
            this.securityService = Aconcagua.App.ServiceProvider.GetService<SecurityService>()!;
            this.paginator.Loader(async (page, size) => {
                var p = new Models.Api.Page<User>();

                await tq.RunTaskAsync("Descargando información de usuarios", async (p1, t) => {
                    await this.securityService
                    .Page(page, size)
                    .WithCancellation(t).ReportProgress(p1)
                    .Ok(res => {
                        p = res;
                    })
                    .RunAsync();
                });
                return p;
            });
            this.MainPaginatorControl.Paginator = this.paginator;
            this.Userlist.ItemsSource = paginator.Items;
        }

        public async Task Load() {
            await this.paginator.Load();
        }

        private async void Userlist_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (Userlist.SelectedItem is User selected) {
                EmptySelectionText.Visibility = Visibility.Collapsed;
                UserDetailsPanel.Visibility = Visibility.Visible;
                await UserDetailsPanel.LoadUser(selected);
            }
        }

        private async void NewUser_Click(object sender, RoutedEventArgs e) {
            var window = new UserCreationWindow {
                Owner = Window.GetWindow(this)
            };
            if (window.ShowDialog() == true) {
                paginator.Page = 1;
                await Load();
                Userlist.SelectedItem = paginator.Items.FirstOrDefault(user => user.Username == window.CreatedUsername);
            }
        }
    }
}
