using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Company {

    public partial class CompanySelector : UserControl, INotifyPropertyChanged {

        private readonly CompanyService _companyService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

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
            _companyService = Aconcagua.App.ServiceProvider.GetService<CompanyService>()!;
            LoadDataAsync();
            // DataContext = this;
        }

        public async void LoadDataAsync() {
            await tq.RunTaskAsync("Descargando información de empresas", async (p, t) => {
                IsBusy = true;
                await _companyService
                    .SpringList()
                    .WithCancellation(t).ReportProgress(p)
                    .Ok(page => {
                        CmbCompanies.ItemsSource = page.Content;
                        if (CmbCompanies.SelectedItem is Models.Classic.Company selected) {
                            Selected = selected;
                        }
                    })
                    .RunAsync();
                IsBusy = false;
            });
        }

        private void CmbCompanies_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if (CmbCompanies.SelectedItem is Models.Classic.Company selected) {
                Selected = selected;
                OnCompanySelected?.Invoke(this, selected);
            }
        }
    }
}
