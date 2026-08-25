using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Aconcagua.Models.Api.Security;

namespace Aconcagua.Views.Shared.Controls {
    public class AuthorityCheckBox : CheckBox {
        // Bandera para evitar que al cambiar el check visualmente se dispare tu API
        private bool _isUpdatingState = false;

        // 1. DependencyProperty para PERMISSION
        public static readonly DependencyProperty PermissionProperty =
            DependencyProperty.Register("Permission", typeof(string), typeof(AuthorityCheckBox),
                new PropertyMetadata(string.Empty, OnPropertyChanged));

        public string Permission {
            get => (string)GetValue(PermissionProperty);
            set => SetValue(PermissionProperty, value);
        }

        // 2. DependencyProperty para AUTHORITIES
        public static readonly DependencyProperty AuthoritiesProperty =
            DependencyProperty.Register("Authorities", typeof(ObservableCollection<Role>), typeof(AuthorityCheckBox),
                new PropertyMetadata(null, OnAuthoritiesPropertyChanged));

        public ObservableCollection<Role> Authorities {
            get => (ObservableCollection<Role>)GetValue(AuthoritiesProperty);
            set => SetValue(AuthoritiesProperty, value);
        }

        // Disparador genérico para cuando cambia el string del Permiso
        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is AuthorityCheckBox control) control.UpdateCheckState();
        }

        // 3. Cuando se asigna la colección, nos suscribimos a sus cambios internos
        private static void OnAuthoritiesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is AuthorityCheckBox control) {
                // Desuscribir de la anterior si existe
                if (e.OldValue is ObservableCollection<Authority> oldCollection) {
                    oldCollection.CollectionChanged -= control.Authorities_CollectionChanged;
                }
                // Suscribir a la nueva
                if (e.NewValue is ObservableCollection<Authority> newCollection) {
                    newCollection.CollectionChanged += control.Authorities_CollectionChanged;
                }
                control.UpdateCheckState();
            }
        }

        // 4. Se ejecuta cuando haces Clear() o Add() en el Window
        private void Authorities_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            UpdateCheckState();
        }

        // 5. Lógica central que marca o desmarca según la colección
        private void UpdateCheckState() {
            if (Authorities == null || string.IsNullOrEmpty(Permission)) return;

            _isUpdatingState = true; // Pausa los eventos de OnChecked/OnUnchecked
            IsChecked = Authorities.Any(a => a.Name == Permission);
            _isUpdatingState = false; // Reanuda los eventos
        }

        protected override void OnChecked(RoutedEventArgs e) {
            base.OnChecked(e);

            // Si el check vino por código (UI cargando), ignorar.
            if (_isUpdatingState || Authorities == null || string.IsNullOrEmpty(Permission)) return;

            if (!Authorities.Any(a => a.Name == Permission)) {
                Authorities.Add(new Role { Name = Permission, Id = 30 });
            }
        }

        protected override void OnUnchecked(RoutedEventArgs e) {
            base.OnUnchecked(e);

            // Si el des-check vino por código (UI cargando), ignorar.
            if (_isUpdatingState || Authorities == null || string.IsNullOrEmpty(Permission)) return;

            var auth = Authorities.FirstOrDefault(a => a.Name == Permission);
            if (auth != null) {
                Authorities.Remove(auth);
            }
        }
    }
}