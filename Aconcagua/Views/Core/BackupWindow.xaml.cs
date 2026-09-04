using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using Aconcagua.ViewModels.Core;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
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
using System.Windows.Shapes;

namespace Aconcagua.Views.Core {
    /// <summary>
    /// Interaction logic for BackupWindow.xaml
    /// </summary>
    public partial class BackupWindow : Window {

        private readonly BackupViewModel vm = Aconcagua.App.ServiceProvider.GetService<BackupViewModel>()!;

        public BackupWindow() {
            InitializeComponent();
        }

        private async void Window_Loaded(object sender, RoutedEventArgs e) {
            await vm.LoadBackups(lstBackups);
        }

        private async void BtnDescargar_Click(object sender, RoutedEventArgs e) {
            if (lstBackups.SelectedItem is Backup selectedBackup) {
                await vm.DownloadBackup(selectedBackup);
            }
        }
    }
}
