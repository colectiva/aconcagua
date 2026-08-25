using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Security {
    /// <summary>
    /// Interaction logic for UserWindow.xaml
    /// </summary>
    public partial class UserWindow : Window, INotifyPropertyChanged {
        private readonly SecurityService _securityService;
        private User _currentUser;

        public ObservableCollection<Role> MisAuthorities { get; set; } = new ObservableCollection<Role>();

        public User CurrentUser {
            get => _currentUser;
            set {
                _currentUser = value;
                OnPropertyChanged();
                LoadUserAuthorities();
            }
        }

        public UserWindow(User current, SecurityService securityService) {
            InitializeComponent();
            _securityService = securityService;
            this.CurrentUser = current;

            this.DataContext = this;
            MisAuthorities.CollectionChanged += async (s, e) => {
                if (CurrentUser == null) return;

                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Add)
                    await _securityService
                    .Grant(CurrentUser.Username, ((Role)e.NewItems[0]).Name)
                    .RunAsync();

                if (e.Action == System.Collections.Specialized.NotifyCollectionChangedAction.Remove)
                    await _securityService
                    .Revoke(CurrentUser.Username, ((Role)e.OldItems[0]).Name)
                    .RunAsync();
            };
        }

        // 2. Cargar permisos del usuario a la UI
        private void LoadUserAuthorities() {
            MisAuthorities.Clear();
            if (CurrentUser?.Authorities != null) {
                foreach (var auth in CurrentUser.Roles) {
                    MisAuthorities.Add(auth);
                }
            }
        }

        // 3. Lógica para guardar cambios
        public void SaveChanges() {
            if (CurrentUser == null) return;

            // Actualiza el modelo local
            CurrentUser.Roles = MisAuthorities.ToList();

            // Aquí llamas a tu API. Según tu interfaz, parece que usas "Roles" para permisos:
            // foreach (var auth in MisAuthorities)
            // {
            //     _securityService.Grant(CurrentUser.Username, auth.Name);
            // }

            // Nota: Deberías calcular qué permisos se agregaron/quitaron 
            // comparando CurrentUser con el estado anterior para llamar a Revoke() o Grant().
        }

        public event PropertyChangedEventHandler PropertyChanged;
        protected void OnPropertyChanged([CallerMemberName] string name = null) =>
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(name));
    }
}
