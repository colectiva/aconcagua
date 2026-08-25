using Aconcagua.Core.App;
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

namespace Aconcagua.Views.Controls {
    /// <summary>
    /// Interaction logic for PaginatorControl.xaml
    /// </summary>
    public partial class PaginatorControl : UserControl {

        public static readonly DependencyProperty PaginatorProperty =
            DependencyProperty.Register("Paginator", typeof(IPaginator), typeof(PaginatorControl));

        public IPaginator Paginator {
            get => (IPaginator)GetValue(PaginatorProperty);
            set => SetValue(PaginatorProperty, value);
        }


        public PaginatorControl() {
            InitializeComponent();
        }

        private async void NextBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.NextPage();
        }

        private async void LastBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.LastPage();

        }

        private async void PrevBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.PreviousPage();
        }

        private async void FirstBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.FirstPage();

        }
    }
}
