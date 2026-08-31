using Aconcagua.Models.Map;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace Aconcagua.Views.Via {
    /// <summary>
    /// Interaction logic for ViaEditionWindow.xaml
    /// </summary>
    public partial class ViaEditionWindow : Window {

        private readonly ViaService _viaService;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public int Id { get; private set; }
        public Models.Map.Via? Updated { get; private set; } = null;

        public ViaEditionWindow() {
            InitializeComponent();
            _viaService = Aconcagua.App.ServiceProvider.GetService<ViaService>()!;
        }

        public ViaEditionWindow(int id): this() {
            Load(id);
        }

        public ViaEditionWindow(Models.Map.Via data): this() {
            UpdateUI(data);
        }

        private async Task Load(int id) {

            await tq.RunTaskAsync("Descargando información de vía", async (p, t) => {
                await _viaService.FindById(id).Ok(UpdateUI).RunAsync();
            });
        }

        private void UpdateUI(Models.Map.Via data) {
            this.Id = data.Id;
            this.nameTxt.Text = data.Name;
            this.categorySelector.SelectedCategory = data.Category;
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

            await tq.RunTaskAsync("Actualizando vía", async (p, t) => {
                await _viaService
                .Update(this.Id, request)
                .Ok(response => {
                    this.Updated = response;
                    this.DialogResult = true;
                    this.Close();
                })
                .RunAsync();
            });
        }
    }
}
