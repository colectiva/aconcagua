using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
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

namespace Aconcagua.Views.Via.Panel {
    /// <summary>
    /// Interaction logic for ViaListPanel.xaml
    /// </summary>
    public partial class ViaListPanel : UserControl {

        private readonly ViaService _viaService;
        private readonly ViaLocalController _viaLocalController;

        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        private readonly Paginator<Models.Map.Via> _paginator = new Paginator<Models.Map.Via>();

        public ViaListPanel() {
            InitializeComponent();
            _viaService = Aconcagua.App.ServiceProvider.GetService<ViaService>()!;
            _viaLocalController = Aconcagua.App.ServiceProvider.GetService<ViaLocalController>()!;
            _paginator
                .PageSize(8)
                .Loader(async (page, size) => {
                    var p = new Page<Models.Map.Via>();
                    await tq.RunTaskAsync("Descargando información de vías", async (p1, t) => {
                        await _viaService
                            .Page(page, size)
                            .WithCancellation(t).ReportProgress(p1)
                            .Ok(s => p = s)
                            .RunAsync();
                    });
                    return p;
                });
            this.MainPaginatorControl.Paginator = _paginator;
            this.viasListBox.ItemsSource = _paginator.Items;
            _paginator.Load();
        }

        private async void viasListBox_SelectionChanged(object sender, SelectionChangedEventArgs e) {
            if(this.viasListBox.SelectedItem is Models.Map.Via selected) {
                await this._viaLocalController.Load(selected);
            }
        }

        private void NewButton_Click(object sender, RoutedEventArgs e) {
            var window = new ViaCreationWindow() {
                Owner = Window.GetWindow(this)
            };
            window.ShowDialog();
            if(window.Created != null) {
                this._paginator.First();
            }
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e) {

        }

        private void EditItem_Click(object sender, RoutedEventArgs e) {
            if (this.viasListBox.SelectedItem is Models.Map.Via selected) {
                var window = new ViaEditionWindow(selected) {
                    Owner = Window.GetWindow(this)
                };
                window.ShowDialog();
                if (window.Updated != null) this._paginator.First();
            }
        }

        private async void MenuItem_Click_1(object sender, RoutedEventArgs e) {
            if (this.viasListBox.SelectedItem is Models.Map.Via selected) {
                var confirmacion = MessageBox.Show(
                    $"¿Eliminar la vía '{selected.Name}'?",
                    "Confirmar eliminación",
                    MessageBoxButton.YesNo,
                    MessageBoxImage.Warning);

                if (confirmacion == MessageBoxResult.Yes) {
                    await _viaService
                        .Remove(selected.Id)
                        .Ok(s => {
                            if (viasListBox.ItemsSource is List<Models.Map.Via> listaActual) {
                                _paginator.First();
                                _viaLocalController.Clear();
                            }
                            MessageBox.Show("Vía eliminada correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                        })
                        .RunAsync();
                }
            }
        }
    }
}
