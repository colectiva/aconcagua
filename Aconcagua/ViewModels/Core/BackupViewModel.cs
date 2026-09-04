using Aconcagua.Models.Api.Security;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Threading;

namespace Aconcagua.ViewModels.Core {
    public class BackupViewModel {
        private readonly BackupService _backupService = Aconcagua.App.ServiceProvider.GetService<BackupService>()!;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public readonly string AppFolder = System.IO.Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aconcagua");

        public BackupViewModel() { }

        public async Task RequestNewBackup() {
            await tq.RunTaskAsync("Solicitando una copia de seguridad de las bases de datos", async (p, t) => {
                await _backupService.CreateBackup()
                    .WithCancellation(t)
                    .ReportProgress(p)
                    .Ok(mess => {
                        p.Report(100);
                        MessageBox.Show(mess.Message, "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    })
                    .RunAsync();
            });
        }

        public async Task LoadBackups(ListBox lstBackups) {
            await tq.RunTaskAsync("Obteniendo información sobre copias de seguridad", async (p, t) => {
                await _backupService.GetBackups()
                    .ReportProgress(p)
                    .WithCancellation(t)
                    .Ok(backups => { 
                        lstBackups.ItemsSource = backups; 
                    })
                    .RunAsync();
            });
        }

        public async Task OpenBackupFolderInExplorer() {
            string appDataPath = System.IO.Path.Combine(AppFolder, "Backups");
            System.IO.Directory.CreateDirectory(appDataPath);
            System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo {
                FileName = appDataPath,
                UseShellExecute = true
            });
            await Task.CompletedTask;
        }

        public async Task DownloadBackup(Backup data) {
            string appDataPath = System.IO.Path.Combine(AppFolder, "Backups");
            System.IO.Directory.CreateDirectory(appDataPath);
            var dlg = new SaveFileDialog {
                InitialDirectory = appDataPath,
                FileName = data.Filename,
                Title = "Seleccionar ubicación de descarga"
            };
            if (dlg.ShowDialog() == true) {
                await tq.RunTaskAsync("Descargando archivo", async (p, t) => {
                    bool success = await _backupService
                        .Download(data.Filename)
                        .ReportProgress(p)
                        .WithCancellation(t)
                        .DownloadAsync(dlg.FileName);
                    if (success) {
                        MessageBox.Show("Archivo descargado correctamente.", "Éxito", MessageBoxButton.OK, MessageBoxImage.Information);
                    }
                });
            }
        }
    }
}
