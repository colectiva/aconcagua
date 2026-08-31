using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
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
using System.Windows.Shapes;

namespace Aconcagua.Views.Core {
    public partial class TaskWindow : Window {
        public TaskQueueService QueueService { get; } = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        public TaskWindow() {
            InitializeComponent();
            DataContext = QueueService;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            if (sender is Button btn && btn.Tag is TaskInfo task) {
                task.Cancel();
            }
        }
    }
}
