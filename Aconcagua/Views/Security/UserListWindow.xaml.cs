using Aconcagua.Core.App;
using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using Microsoft.Extensions.DependencyInjection;

namespace Aconcagua.Views.Security {
    public class MockUserViewModel {
        public List<MockUser> MockUsers { get; set; }

        public MockUserViewModel() {
            MockUsers = new List<MockUser> {
                new MockUser { Username = "maximo_admin" },
                new MockUser { Username = "operador_puerto" },
                new MockUser { Username = "invitado_01" }
            };
        }
    }

    public class MockUser {
        public string Username { get; set; }
    }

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

        private void Userlist_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (Userlist.SelectedItem is User selected) {
                var window = new UserWindow(selected) {
                    Owner = Window.GetWindow(this),
                };
                window.Show();
            }
        }
    }
}
