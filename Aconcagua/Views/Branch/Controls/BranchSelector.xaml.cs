using System;
using System.Collections.Generic;
using System.ComponentModel;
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
using Aconcagua.Models.Classic;

namespace Aconcagua.Views.Branch.Controls {
    /// <summary>
    /// Interaction logic for BranchSelector.xaml
    /// </summary>
    public partial class BranchSelector : UserControl, INotifyPropertyChanged {
        public static readonly DependencyProperty SelectedBranchProperty =
           DependencyProperty.Register(
               nameof(SelectedBranch),
               typeof(Models.Classic.Branch),
               typeof(BranchSelector),
               new PropertyMetadata(null, SelectedBranchChanged));

        public Models.Classic.Branch SelectedBranch {
            get => (Models.Classic.Branch)GetValue(SelectedBranchProperty);
            set => SetValue(SelectedBranchProperty, value);
        }

        public string SelectedBranchText =>
            SelectedBranch == null
                ? "Ningún ramal seleccionado"
                : SelectedBranch.PrettyPrint;

        public string ButtonText =>
            SelectedBranch == null
                ? "Seleccionar"
                : "Cambiar";

        public BranchSelector() {
            InitializeComponent();
        }

        private static void SelectedBranchChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {
            var control = (BranchSelector)d;

            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(SelectedBranchText)));

            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(ButtonText)));
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e) {
            var window = new BranchSelectorWindow(SelectedBranch) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (window.ShowDialog() == true) {
                SelectedBranch = window.SelectedBranch;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
