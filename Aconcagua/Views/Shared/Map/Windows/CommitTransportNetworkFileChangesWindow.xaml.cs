using Aconcagua.Views.Shared.Map.Impl;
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
using System.Windows.Shapes;

namespace Aconcagua.Views.Shared.Map.Windows
{
    /// <summary>
    /// Interaction logic for CommitTransportNetworkFileChangesWindow.xaml
    /// </summary>
    public partial class CommitTransportNetworkFileChangesWindow : Window {

        private readonly TransportNetworkFileManager transportNetworkFileManager = Aconcagua.App.ServiceProvider.GetService<TransportNetworkFileManager>()!;
        private readonly PointLocalManagerImpl pointLocalManager = Aconcagua.App.ServiceProvider.GetService<PointLocalManagerImpl>()!;

        public CommitTransportNetworkFileChangesWindow() {
            InitializeComponent();
            this.Load();
        }

        public void Load() {
            var nodesCount = pointLocalManager.Points.Values.Count(mp => mp.Data.Id < 0);
            var navigableCount = 0;
            var walkableCount = 0;
            var serviceableCount = 0;
            foreach(var mp in pointLocalManager.Points.Values) {
                navigableCount += mp.Navigables.Count(n => n.Data.Id < 0);
                walkableCount += mp.Walkables.Count(w => w.Data.Id < 0);
                serviceableCount += mp.Serviceables.Count(s => s.Data.Id < 0);
            }
            this.txtNodes.Text = $"{nodesCount} Nodos";
            this.txtNavigableEdges.Text = $"{navigableCount} Aristas navegables";
            this.txtWalkableEdges.Text = $"{walkableCount} Aristas terrestres";
            this.txtServiceableEdges.Text = $"{serviceableCount} Aristas de recorrido";
            this.txtFilename.Text = transportNetworkFileManager.OpenedFilePath;
            this.btnCommitChanges.IsEnabled = true;
        }

        private void btnCommitChanges_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = true;
            this.Close();
        }

        private void btnCancel_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
        }
    }
}
