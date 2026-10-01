using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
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

namespace Aconcagua.Views.Route.Controls {
    /// <summary>
    /// Interaction logic for RouteSelector.xaml
    /// </summary>
    public partial class RouteSelector : UserControl {
        public static readonly DependencyProperty BranchProperty =
            DependencyProperty.Register(
                nameof(Branch),
                typeof(Models.Classic.Branch),
                typeof(RouteSelector),
                new PropertyMetadata(null, BranchChanged));


        public Models.Classic.Branch? Branch {
            get => (Models.Classic.Branch?)GetValue(BranchProperty);
            set => SetValue(BranchProperty, value);
        }


        public static readonly DependencyProperty SelectedRouteProperty =
            DependencyProperty.Register(
                nameof(SelectedRoute),
                typeof(Models.Classic.Route),
                typeof(RouteSelector),
                new FrameworkPropertyMetadata(
                    null,
                    FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));


        public Models.Classic.Route? SelectedRoute {
            get => (Models.Classic.Route?)GetValue(SelectedRouteProperty);
            set => SetValue(SelectedRouteProperty, value);
        }


        public ObservableCollection<Models.Classic.Route> Routes { get; } = new();


        private readonly RouteService _routeService;


        public RouteSelector() {

            InitializeComponent();

            _routeService =
                Aconcagua.App.ServiceProvider
                    .GetRequiredService<RouteService>();
        }


        private static async void BranchChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {

            var control = (RouteSelector)d;

            await control.LoadRoutesAsync();
        }


        private async Task LoadRoutesAsync() {

            Routes.Clear();
            SelectedRoute = null;

            if (Branch != null) {
                if (Branch.Routes != null) {

                    foreach (var route in Branch.Routes)
                        Routes.Add(route);

                    return;
                }

            }


            await _routeService
                .FindByBranch(Branch.Id)
                .Ok(res => {

                    foreach (var route in res)
                        Routes.Add(route);

                })
                .RunAsync();



        }
    }
}
