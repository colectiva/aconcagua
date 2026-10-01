using Aconcagua.ViewModels.Branches;
using System.Windows;

namespace Aconcagua.Views.Branch.Windows {
    /// <summary>
    /// Interaction logic for BranchEditionWindow.xaml
    /// </summary>
    public partial class BranchEditionWindow : Window {

        public Models.Classic.Branch File;

        public BranchEditionViewModel ViewModel { get; set; }
        public BranchEditionWindow() {
            InitializeComponent();
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            this.DialogResult = false;
            this.Close();
            return;
        }

        public BranchEditionWindow(int id) : this() {
            ViewModel = new BranchEditionViewModel(id);
            ViewModel.OnSuccess += (s, e) => {
                MessageBox.Show($"Se modificó el ramal #{e.Id}. ", $"Éxito");
                DialogResult = true;
                File = e;
                this.Close();
            };
            DataContext = ViewModel;

        }

        public BranchEditionWindow(Models.Classic.Branch data) : this() {
            ViewModel = new BranchEditionViewModel(data);
            ViewModel.OnSuccess += (s, e) => {
                MessageBox.Show($"Se modificó el ramal #{e.Id}. ", $"Éxito");
                DialogResult = true;
                File = e;
                this.Close();
            };
            DataContext = ViewModel;

        }
    }
}
