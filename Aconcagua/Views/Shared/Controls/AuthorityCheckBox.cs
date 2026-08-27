using System.Collections.ObjectModel;
using System.Collections.Specialized;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using Aconcagua.Models.Api.Security;

namespace Aconcagua.Views.Shared.Controls {
    public class AuthorityCheckBox : CheckBox {
        private bool _isUpdatingState = false;

        public static readonly DependencyProperty PermissionProperty =
            DependencyProperty.Register("Permission", typeof(string), typeof(AuthorityCheckBox),
                new PropertyMetadata(string.Empty, OnPropertyChanged));

        public string Permission {
            get => (string)GetValue(PermissionProperty);
            set => SetValue(PermissionProperty, value);
        }

        public static readonly DependencyProperty AuthoritiesProperty =
            DependencyProperty.Register("Authorities", typeof(ObservableCollection<Role>), typeof(AuthorityCheckBox),
                new PropertyMetadata(null, OnAuthoritiesPropertyChanged));

        public ObservableCollection<Role> Authorities {
            get => (ObservableCollection<Role>)GetValue(AuthoritiesProperty);
            set => SetValue(AuthoritiesProperty, value);
        }

        private static void OnPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is AuthorityCheckBox control) control.UpdateCheckState();
        }

        private static void OnAuthoritiesPropertyChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is AuthorityCheckBox control) {
                if (e.OldValue is ObservableCollection<Authority> oldCollection) {
                    oldCollection.CollectionChanged -= control.Authorities_CollectionChanged;
                }
                if (e.NewValue is ObservableCollection<Authority> newCollection) {
                    newCollection.CollectionChanged += control.Authorities_CollectionChanged;
                }
                control.UpdateCheckState();
            }
        }

        private void Authorities_CollectionChanged(object sender, NotifyCollectionChangedEventArgs e) {
            UpdateCheckState();
        }

        private void UpdateCheckState() {
            if (Authorities == null || string.IsNullOrEmpty(Permission)) return;

            _isUpdatingState = true; 
            IsChecked = Authorities.Any(a => a.Name == Permission);
            _isUpdatingState = false; 
        }

        protected override void OnChecked(RoutedEventArgs e) {
            base.OnChecked(e);

            if (_isUpdatingState || Authorities == null || string.IsNullOrEmpty(Permission)) return;

            if (!Authorities.Any(a => a.Name == Permission)) {
                Authorities.Add(new Role { Name = Permission, Id = 30 });
            }
        }

        protected override void OnUnchecked(RoutedEventArgs e) {
            base.OnUnchecked(e);

            if (_isUpdatingState || Authorities == null || string.IsNullOrEmpty(Permission)) return;

            var auth = Authorities.FirstOrDefault(a => a.Name == Permission);
            if (auth != null) {
                Authorities.Remove(auth);
            }
        }
    }
}