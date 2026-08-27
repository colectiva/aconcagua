using Aconcagua.Services.Classic;
using Aconcagua.Views.App;
using Aconcagua.Views.Shared.Map;
using Microsoft.Extensions.DependencyInjection;
using System;
using System.Collections.Generic;
using System.Diagnostics;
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

namespace Aconcagua.Views.Shared.Menu {
    /// <summary>
    /// Interaction logic for MainMenu.xaml
    /// </summary>
    public partial class MainMenu : UserControl {

        private readonly ItineraryLocalRepository itineraryLocalRepository;
        private readonly RouteLocalRepository routeLocalRepository;

        public MainMenu() {
            InitializeComponent();
            if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) {
                itineraryLocalRepository = Aconcagua.App.ServiceProvider.GetRequiredService<ItineraryLocalRepository>()!;
                routeLocalRepository = Aconcagua.App.ServiceProvider.GetRequiredService<RouteLocalRepository>()!;
                //_itineraryService = App.Services.GetRequiredService<ItineraryService>();
                //_dockService = App.Services.GetRequiredService<DockService>();

                itineraryLocalRepository.OnItineraryStateChanged += ItineraryLocalRepository_OnItineraryStateChanged;
                routeLocalRepository.OnRouteStateChanged += RouteLocalRepository_OnRouteStateChanged;

                if (Window.GetWindow(this) is MainWindow window) {
                   
                }

            }
        }

        private void RouteLocalRepository_OnRouteStateChanged1(object? sender, Models.Classic.Route? e) {
            throw new NotImplementedException();
        }

        public void ItineraryLocalRepository_OnItineraryStateChanged(object? sender, Models.Classic.Itinerary? data) {
            var visibility = data != null ? Visibility.Visible : Visibility.Collapsed;
            this.SelectedItinerary__Options.Visibility = visibility;
            //CreateRouteFromSelectedItineraryMenuItem.Visibility = visibility; // #MenuIteme
            //CreateRouteFromSelectedItineraryMenuSeparator.Visibility = visibility; // #MenuIteme
        }

        public void RouteLocalRepository_OnRouteStateChanged(object? sender, Models.Classic.Route? data) {
            var visibility = data != null ? Visibility.Visible : Visibility.Collapsed;
            this.SelectedRoute__Options.Visibility = visibility;
            //CreateRouteFromSelectedItineraryMenuItem.Visibility = visibility; // #MenuIteme
            //CreateRouteFromSelectedItineraryMenuSeparator.Visibility = visibility; // #MenuIteme
        }

        private void BtnMinimize_Click(object sender, RoutedEventArgs e) {
            Window.GetWindow((DependencyObject)sender)?.SetCurrentValue(Window.WindowStateProperty, WindowState.Minimized);
        }

        private void BtnMaximize_Click(object sender, RoutedEventArgs e) {
            var win = Window.GetWindow((DependencyObject)sender);
            if (win != null) {
                win.WindowState = win.WindowState == WindowState.Maximized ? WindowState.Normal : WindowState.Maximized;
            }
        }

        private void BtnClose_Click(object sender, RoutedEventArgs e) {
            Window.GetWindow((DependencyObject)sender)?.Close();
        }

        private void TabItem_PreviewMouseLeftButtonDown(object sender, MouseButtonEventArgs e) {
           
        }

        private void Collapse() {
            this.HiddenTab.IsSelected = true;
        }

        private void CollapseToggleButton_Click(object sender, RoutedEventArgs e) {
            this.Collapse();
        }

        private void Button_Click(object sender, RoutedEventArgs e) {

        }

        private async void TP_Muelles_Recargar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow mainWindow) {
                await mainWindow.Menu_RefreshDocks(sender, e);
                // this.Collapse();
            }
        }

        private void TP_Itinerarios_Administrar_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                window.ItinerariesListMenuItem_Click(sender, e);
                // this.Collapse();
            }
        }

        private async void TP_ITS_RecargarParadas_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                await window.itineraryLocalRepository.DownloadStopovers();
                // this.Collapse();
            }
        }

        private void TP_ITS_Propiedades_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ItineraryPropertiesShow();
                // this.Collapse();
            }
        }

        private async void TP_Itinerarios_CrearRuta_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                await window.CreateRouteFromSelectedItineraryMenuItem_Click();
                // this.Collapse();
            }
        }

        private void TP_Rutas_Administrar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.RoutesListMenuItem_Click(sender, e);
                // this.Collapse();
            }
        }

        private async void TP_RTS_RecargarHorarios_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                await window.routeLocalRepository.DownloadSchedules();
                // this.Collapse();
            }
        }

        private void TP_RTS_Propiedades_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.RoutePropertiesShow();
                // this.Collapse();
            }
        }

        private void TP_Itinerarios_Limpiar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.itineraryLocalRepository.ClearCurrentItinerary();
                // this.Collapse();
            }
        }

        private void TP_Rutas_Limpiar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.routeLocalRepository.ClearCurrentRoute();
                //this.Collapse();
            }
        }

        private void U_ListarUsuarios_Click(object sender, RoutedEventArgs e) {

        }

        private async void TabControl_Selected(object sender, RoutedEventArgs e) {
            if (e.Source is TabControl tabControl) {

                if (tabControl.SelectedItem is TabItem selectedTab) {
                    string headerText = selectedTab.Header?.ToString() ?? string.Empty;
                    string tabName = selectedTab.Name;
                    if (tabName.Equals("Users")) {
                        await this.userList.Load();
                    }
                }
            }
        }

        private void U_CambiarCuenta_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                window.OpenLoginModal();
            }
        }

        private void U_Version_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                var w = new VersionWindow() {
                    Owner = window,
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                w.ShowDialog();
            }
        }

        private void MapTileProviderList_ProviderChanged(object sender, GMap.NET.MapProviders.GMapProvider e) {
            if(Window.GetWindow(this) is MainWindow window) {
                window.MapControl.MapProvider = e;
            }
        }

        private void M_ZoomIn_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                var control = window.MapControl;
                control.Zoom += 1;
                Debug.WriteLine($"Zoom: {control.Zoom}");
            }
        }

        private void M_ZoomOut_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                var control = window.MapControl;
                control.Zoom -= 1;
                Debug.WriteLine($"Zoom: {control.Zoom}");
            }
        }

        private void M_Limpiar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                var control = window.MapControl;
                window.itineraryLocalRepository.ClearCurrentItinerary();
                window.routeLocalRepository.ClearCurrentRoute();
                window.Menu_ClearDocks(sender, e);
            }
        }

        private void TP_Muelles_Listar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.OpenDockPanel();
            }
        }
    }
}
