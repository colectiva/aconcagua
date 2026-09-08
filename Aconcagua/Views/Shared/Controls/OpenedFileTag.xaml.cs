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

namespace Aconcagua.Views.Shared.Controls
{
    /// <summary>
    /// Interaction logic for OpenedFileTag.xaml
    /// </summary>
    public partial class OpenedFileTag : UserControl
    {

        private readonly TransportNetworkFileManager transportNetworkFileManager = Aconcagua.App.ServiceProvider.GetService<TransportNetworkFileManager>()!;
        public OpenedFileTag() {
            InitializeComponent();
            transportNetworkFileManager.FileOpened += TransportNetworkFileManager_FileOpened;
        }

        private void TransportNetworkFileManager_FileOpened(object? sender, string e) {
            txtFileName.Text = System.IO.Path.GetFileName(e);
        }

        private void btnCloseFile_Click(object sender, RoutedEventArgs e) {
            transportNetworkFileManager.Close();
        }
    }
}
