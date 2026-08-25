using Aconcagua.Services.Classic;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Company {

    public partial class CompanySelector : UserControl, INotifyPropertyChanged {

        public static readonly DependencyProperty SelectedProperty =
                DependencyProperty.Register(
                    nameof(Selected),
                    typeof(Models.Classic.Company),
                    typeof(CompanySelector),
                    new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public Models.Classic.Company Selected {
            get => (Models.Classic.Company)GetValue(SelectedProperty);
            set => SetValue(SelectedProperty, value);
        }

        public event EventHandler<Models.Classic.Company> OnCompanySelected;

        public event PropertyChangedEventHandler PropertyChanged;

        private bool _isBusy;
        public bool IsBusy {
            get => _isBusy;
            set {
                _isBusy = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotBusy)));
            }
        }

        public bool IsNotBusy => !IsBusy;

        public CompanySelector() {
            InitializeComponent();
            // DataContext = this;
        }

        public async void LoadDataAsync(CompanyService companyService) {
            IsBusy = true;
            await companyService
                .SpringList()
                .Ok(page => {
                    CmbCompanies.ItemsSource = page.Content;
                })
                .RunAsync();
            IsBusy = false;
        }

        private void CmbCompanies_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (CmbCompanies.SelectedItem is Models.Classic.Company selected) {
                Selected = selected;
                OnCompanySelected?.Invoke(this, selected);
            }
        }
    }
}
