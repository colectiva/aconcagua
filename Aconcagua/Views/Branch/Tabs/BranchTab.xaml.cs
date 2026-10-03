using Aconcagua.ViewModels.Branches;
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

namespace Aconcagua.Views.Branch.Tabs {
    /// <summary>
    /// Interaction logic for BranchTab.xaml
    /// </summary>
    public partial class BranchTab : UserControl {

        private BranchViewModel Model { get; }
        public BranchTab(int branchId) {
            InitializeComponent();
            this.Model = new BranchViewModel(branchId);
            this.DataContext = this.Model;
        }

        private async void UserControl_Loaded(object sender, RoutedEventArgs e) {
            await this.Model.LoadAsync();
        }
    }
}
