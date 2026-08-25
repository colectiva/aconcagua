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

namespace Aconcagua.Views.Dock {
    /// <summary>
    /// Interaction logic for DockConfirmDeletionWindow.xaml
    /// </summary>
    public partial class DockConfirmDeletionWindow : Window {
        public DockConfirmDeletionWindow(Models.Classic.Dock dock) {
            InitializeComponent();
            TxtMessage.Text = $"¿Está seguro que desea eliminar el muelle '{dock.Name}'?\n\nEsta acción no se puede deshacer.";
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e) {
            DialogResult = true;
        }

        private void BtnCancel_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }
    }
}
