using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Security {

    public partial class UserWindow : UserControl, INotifyPropertyChanged {
        private readonly SecurityService _securityService;
        private User? _currentUser;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private bool _loadingAuthorities;

        public ObservableCollection<Role> MisAuthorities { get; set; } = new ObservableCollection<Role>();

        public User? CurrentUser {
            get => _currentUser;
            set {
                _currentUser = value;
                OnPropertyChanged();
            }
        }

        public UserWindow() {
            InitializeComponent();
            _securityService = Aconcagua.App.ServiceProvider.GetService<SecurityService>()!;
            this.DataContext = this;
            MisAuthorities.CollectionChanged += async (s, e) => {
                if (_loadingAuthorities || CurrentUser == null) return;

                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                    await tq.RunTaskAsync("Concediendo permiso", async (p, t) => {
                        await _securityService
                            .Grant(CurrentUser.Username, ((Role)e.NewItems[0]).Name)
                            .WithCancellation(t).ReportProgress(p)
                            .RunAsync();
                    });

                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                    await tq.RunTaskAsync("Denegando permiso", async (p, t) => {
                        await _securityService
                            .Revoke(CurrentUser.Username, ((Role)e.OldItems[0]).Name)
                            .WithCancellation(t).ReportProgress(p)
                            .RunAsync();
                    });
            };
        }

        public Task LoadUser(User current) {
            _loadingAuthorities = true;
            CurrentUser = current;
            MisAuthorities.Clear();
            foreach (var role in current.Roles ?? new List<Role>()) {
                MisAuthorities.Add(role);
            }
            _loadingAuthorities = false;
            return Task.CompletedTask;
        }

        public void SaveChanges() {
            if (CurrentUser == null) return;
            CurrentUser.Roles = MisAuthorities.ToList();
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
