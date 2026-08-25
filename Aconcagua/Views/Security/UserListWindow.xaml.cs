using Aconcagua.Core.App;
using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Security {

    public partial class UserListWindow : Window {

        private readonly SecurityService securityService;
        private readonly Paginator<User> paginator = new Paginator<User>(); 

        public UserListWindow(SecurityService securityService) {
            InitializeComponent();
            this.securityService = securityService;
            this.paginator.Loader(async (page, size) => {
                var p = new Models.Api.Page<User>();
                await this.securityService
                    .Page(page, size)
                    .Ok(res => {
                        p = res;
                    })
                    .RunAsync();
                return p;
            });
            this.MainPaginatorControl.Paginator = this.paginator;
            this.Userlist.ItemsSource = paginator.Items;
            this.paginator.Load();
        }

        private void Userlist_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (Userlist.SelectedItem is User selected) {
                var window = new UserWindow(selected, this.securityService) {
                    Owner = this,
                    WindowStartupLocation = WindowStartupLocation.CenterScreen
                };
                window.Show();
            }
        }
    }
}
