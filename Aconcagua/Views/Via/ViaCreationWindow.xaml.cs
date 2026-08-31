using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Via {
    /// <summary>
    /// Interaction logic for ViaCreationWindow.xaml
    /// </summary>
    public partial class ViaCreationWindow : Window {

        private readonly ViaService _viaService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public Models.Map.Via? Created { get; private set; } = null;

        public ViaCreationWindow() {
            InitializeComponent();
            _viaService = Aconcagua.App.ServiceProvider.GetService<ViaService>()!;
        }

        private void CancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
        }

        private bool Validate() {
            var name = this.nameTxt.Text;
            if (String.IsNullOrWhiteSpace(name)) 
                return false;
            var cat = this.categorySelector.SelectedCategory;
            if (cat == null)
                return false;
            return true;
        }


        private async void AcceptBtn_Click(object sender, RoutedEventArgs e) {
            if (!Validate()) return;
            var request = new ViaCreationRequest() {
                Name = this.nameTxt.Text,
                Category = this.categorySelector.SelectedCategory
            };

            await tq.RunTaskAsync("Creando vía", async (p, t) => {
                await _viaService
                .Create(request)
                .WithCancellation(t).ReportProgress(p)
                .Ok(response => {
                    this.Created = response;
                    this.DialogResult = true;
                    this.Close();
                })
                .RunAsync();
            });
        }

    }
}
