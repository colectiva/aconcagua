using Aconcagua.Core.App;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua.Views.Shared.Controls {
    /// <summary>
    /// Interaction logic for VerticalBoxPaginatorControl.xaml
    /// </summary>
    public partial class VerticalBoxPaginatorControl : UserControl {
        public static readonly DependencyProperty PaginatorProperty =
           DependencyProperty.Register("Paginator", typeof(IPaginator), typeof(VerticalBoxPaginatorControl));

        public IPaginator Paginator {
            get => (IPaginator)GetValue(PaginatorProperty);
            set => SetValue(PaginatorProperty, value);
        }
        public VerticalBoxPaginatorControl() {
            InitializeComponent();
        }
        private async void NextBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.NextPage();
        }

        private async void PrevBtn_Click(object sender, RoutedEventArgs e) {
            await Paginator.PreviousPage();
        }
    }
}
