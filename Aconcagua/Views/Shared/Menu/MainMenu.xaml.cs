using Aconcagua.Services.Classic;
using Aconcagua.Services.Map;
using Aconcagua.ViewModels.Core;
using Aconcagua.Views.App;
using Aconcagua.Views.Branch.Panels;
using Aconcagua.Views.Core;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Itinerary.Windows;
using Aconcagua.Views.Route;
using Aconcagua.Views.Route.Panels;
using Aconcagua.Views.Shared.Map;
using Aconcagua.Views.Shared.Map.Impl;
using Aconcagua.Views.Shared.Map.Panels;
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

        private readonly BackupViewModel backupViewModel = Aconcagua.App.ServiceProvider.GetService<BackupViewModel>()!;
        private readonly ItineraryLocalRepository itineraryLocalRepository;
        private readonly MapService mapService;
        private readonly MarkerDesignRepository markerDesignRepository;
        private readonly PointLocalManagerImpl pointLocalManager;
        private readonly MainTabService mainTabService = Aconcagua.App.ServiceProvider.GetService<MainTabService>()!;
        private readonly RouteLocalRepository routeLocalRepository;
        private readonly NetworkStationLocalManager networkStationLocalManager = Aconcagua.App.ServiceProvider.GetService<NetworkStationLocalManager>()!;
        private readonly TransportNetworkFileManager transportNetworkFileManager = Aconcagua.App.ServiceProvider.GetService<TransportNetworkFileManager>()!;
        private NodePropertiesPanel? nodePropertiesPanel;

        public MainMenu() {
            InitializeComponent();
            if (!System.ComponentModel.DesignerProperties.GetIsInDesignMode(this)) {
                itineraryLocalRepository = Aconcagua.App.ServiceProvider.GetRequiredService<ItineraryLocalRepository>()!;
                mapService = Aconcagua.App.ServiceProvider.GetService<MapService>()!;
                markerDesignRepository = Aconcagua.App.ServiceProvider.GetService<MarkerDesignRepository>()!;
                pointLocalManager = Aconcagua.App.ServiceProvider.GetService<PointLocalManagerImpl>()!;
                routeLocalRepository = Aconcagua.App.ServiceProvider.GetRequiredService<RouteLocalRepository>()!;
                //_itineraryService = App.Services.GetRequiredService<ItineraryService>();
                //_dockService = App.Services.GetRequiredService<DockService>();

                itineraryLocalRepository.OnItineraryStateChanged += ItineraryLocalRepository_OnItineraryStateChanged;
                routeLocalRepository.OnRouteStateChanged += RouteLocalRepository_OnRouteStateChanged;

                pointLocalManager.OnCreationModeStateChanged += PointLocalManager_OnCreationModeStateChanged;
                pointLocalManager.OnSelectionChanged += PointLocalManager_OnSelectionChanged;

                transportNetworkFileManager.FileOpened += TransportNetworkFileManager_FileOpened;

                if (Window.GetWindow(this) is MainWindow window) {
                   
                }

            }
        }

        private async void M_AppendFile_Click(object sender, RoutedEventArgs e) {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog {
                Filter = "Transport Network File (*.tnet)|*.tnet",
                Title = "Seleccionar TNET para adjuntar"
            };
            if (openFileDialog.ShowDialog() == true) {
                var optionsWindow = new Aconcagua.Views.Shared.Map.Windows.AppendTransportNetworkOptionsWindow {
                    Owner = Window.GetWindow(this)
                };
                if (optionsWindow.ShowDialog() == true) {
                    await transportNetworkFileManager.Append(openFileDialog.FileName, optionsWindow.InvertSequences);
                }
            }
        }

        private void M_ToggleLayerPriority_Click(object sender, RoutedEventArgs e) {
            markerDesignRepository.ToggleLayerPriority();
            M_ToggleLayerPriority.Content = markerDesignRepository.DocksOnTop
                ? "Red debajo de muelles"
                : "Red encima de muelles";
        }

        private void TransportNetworkFileManager_FileOpened(object? sender, string e) {
            bool fileOpened = !string.IsNullOrEmpty(e);
            this.StackPanel__ShowWhenFileOpened.Visibility = fileOpened ? Visibility.Visible : Visibility.Collapsed;
            this.M_Commit.Visibility = fileOpened ? Visibility.Visible : Visibility.Collapsed;
            this.M_SaveBig__ShowWhenNoFileOpened.Visibility = !fileOpened ? Visibility.Visible : Visibility.Collapsed;
        }

        private void PointLocalManager_OnSelectionChanged(object? sender, ManageablePoint? e) {
            bool showButton = !(e == null);
            this.hcc_SelectedNode.Visibility = showButton ? Visibility.Visible : Visibility.Collapsed;

            if (Window.GetWindow(this) is MainWindow window) {
                if (e == null) {
                    window.CloseSidePanel("B");
                    return;
                }

                nodePropertiesPanel ??= new NodePropertiesPanel();
                nodePropertiesPanel.Load(e);
                window.ShowPanelB(nodePropertiesPanel);
            }
        }

        private void PointLocalManager_OnCreationModeStateChanged(object? sender, bool on) {
            this.M_ActivarCN.Visibility = on ? Visibility.Collapsed : Visibility.Visible;
            this.M_DesactivarCN.Visibility = !on ? Visibility.Collapsed : Visibility.Visible;
            this.MaxCapacityMenuHeaderedContentControl.Visibility = on ? Visibility.Visible : Visibility.Collapsed;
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
                await markerDesignRepository.RefreshDocks();
                // this.Collapse();
            }
        }

        private void TP_Itinerarios_Administrar_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new ItineraryListWindow());
                // this.Collapse();
            }
        }

        private async void TP_ITS_RecargarParadas_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                await itineraryLocalRepository.DownloadStopovers();
                // this.Collapse();
            }
        }

        private void TP_ITS_Propiedades_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window && itineraryLocalRepository.current != null) {
                var panel = new ItineraryPropertiesView();
                panel.Load(itineraryLocalRepository.current);
                window.ShowPanelR1(panel);
                // this.Collapse();
            }
        }

        private async void TP_Itinerarios_CrearRuta_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window && itineraryLocalRepository.current != null) {
                var w = new RouteCreationWindow() {
                    Owner = window
                };
                w.ShowDialog();
                if (w.DialogResult == true && w.Created != null) {
                    await routeLocalRepository.LoadRoute(w.Created);
                }
                // this.Collapse();
            }
        }

        private void TP_Rutas_Administrar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new RouteListWindow());
                // this.Collapse();
            }
        }

        private async void TP_RTS_RecargarHorarios_Click(object sender, RoutedEventArgs e) {
            await routeLocalRepository.DownloadSchedules();
            // this.Collapse();
        }

        private void TP_RTS_Propiedades_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window && routeLocalRepository.current != null) {
                var panel = new RoutePropertiesView();
                panel.Load(routeLocalRepository.current);
                window.ShowPanelR1(panel);
            }
        }

        private void TP_Itinerarios_Limpiar_Click(object sender, RoutedEventArgs e) {
            itineraryLocalRepository.ClearCurrentItinerary();
            // this.Collapse();
        }

        private void TP_Rutas_Limpiar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                routeLocalRepository.ClearCurrentRoute();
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
            mapService.Map.MapProvider = e;
        }

        private void M_ZoomIn_Click(object sender, RoutedEventArgs e) {
            if(Window.GetWindow(this) is MainWindow window) {
                var control = mapService.Map;
                control.Zoom += 1;
                Debug.WriteLine($"Zoom: {control.Zoom}");
            }
        }

        private void M_ZoomOut_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                var control = mapService.Map;
                control.Zoom -= 1;
                Debug.WriteLine($"Zoom: {control.Zoom}");
            }
        }

        private void M_Limpiar_Click(object sender, RoutedEventArgs e) {
            var control = mapService.Map;
            itineraryLocalRepository.ClearCurrentItinerary();
            routeLocalRepository.ClearCurrentRoute();
            markerDesignRepository.Clear();
            pointLocalManager.Clear();
        }

        private void TP_Muelles_Listar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new Aconcagua.Views.Dock.Panels.DockPanel());
            }
        }

        private void TP_Vias_Administrar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new Aconcagua.Views.Via.Panel.ViaListPanel());
            }
        }

        private async void M_CargarNodos_Click(object sender, RoutedEventArgs e) {
            await pointLocalManager.DownloadPoints();
        }

        private void M_ActivarCN_Click(object sender, RoutedEventArgs e) {
            pointLocalManager.CreationMode = true;
        }

        private void M_DesactivarCN_Click(object sender, RoutedEventArgs e) {
            pointLocalManager.CreationMode = false;
        }

        private void CapacitySlider_ValueChanged(object sender, int e) {
            pointLocalManager.Capacity = Convert.ToInt32(e);
        }

        private void M_DeseleccionarNodo_Click(object sender, RoutedEventArgs e) {
            pointLocalManager.Selected = null;
        }

        private void U_Tareas_Click(object sender, RoutedEventArgs e) {
            var w = new TaskWindow() {
                Owner = Window.GetWindow(this)
            };
            w.Show();
        }

        private async void U_Backups_Click(object sender, RoutedEventArgs e) {
            await backupViewModel.RequestNewBackup();
        }

        private async void U_ListBackups_Click(object sender, RoutedEventArgs e) {
            var window = new BackupWindow() {
                Owner = Window.GetWindow(this)
            };
            window.Show();
        }

        private async void U_LocalBackups_Click(object sender, RoutedEventArgs e) {
            await backupViewModel.OpenBackupFolderInExplorer();
        }
        
        private async void M_SaveAs_Click(object sender, RoutedEventArgs e) {
            var saveFileDialog = new Microsoft.Win32.SaveFileDialog {
                Filter = "Transport Network File (*.tnet)|*.tnet",
                DefaultExt = ".tnet"
            };
            if (saveFileDialog.ShowDialog() == true) {
                await transportNetworkFileManager.Export(saveFileDialog.FileName, "Red de transporte sin nombre");
            }
        }

        private async void M_LoadFile_Click(object sender, RoutedEventArgs e) {
            var openFileDialog = new Microsoft.Win32.OpenFileDialog {
                Filter = "Transport Network File (*.tnet)|*.tnet"
            };
            if (openFileDialog.ShowDialog() == true) {
                await transportNetworkFileManager.Import(openFileDialog.FileName);
            }
        }

        private async void M_Save_Click(object sender, RoutedEventArgs e) {
            if(String.IsNullOrEmpty(transportNetworkFileManager.OpenedFilePath)) {
                M_SaveAs_Click(sender, e);
            } else {
                await transportNetworkFileManager.Export("Red de transporte sin nombre");
            }
        }

        private async void M_Commit_Click(object sender, RoutedEventArgs e) {
            await transportNetworkFileManager.Commit();
        }

        private async void M_EliminarNodo_Click(object sender, RoutedEventArgs e) {
            var mp = pointLocalManager.Selected;
            if (mp == null) return;
            await pointLocalManager.DeletePoint(mp);
        }

        private async void C_UpdateNSs_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new Aconcagua.Views.Tide.Panels.NetworkStationsPanel());
            }
        }

        private void TP_Ramales_Administrar_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.ShowPanelR0(new BranchPanel());
            }
        }

        private void TP_Ruta_Condiciones_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window && routeLocalRepository.current != null) {
                window.ShowPanelR1(new RouteConditionPanel(routeLocalRepository.current.Id));
            }
        }

        private void TP_Itinerarios_CopiarHorarios_Click(object sender, RoutedEventArgs e) {
            if(itineraryLocalRepository.current != null) {
                var window = new CopyStopoversWindow(itineraryLocalRepository.current) {
                    Owner = Window.GetWindow(this),
                    WindowStartupLocation = WindowStartupLocation.CenterOwner
                };
                window.ShowDialog();
            }
        }

        private void TP_Op_Departures_Click(object sender, RoutedEventArgs e) {
            var dep_window = Aconcagua.App.ServiceProvider.GetRequiredService<DepartureWindow>();
            mainTabService.OpenTab("Estado del transporte", dep_window);
        }

        private void U_Test1_Click(object sender, RoutedEventArgs e) {
            var panel = new TextBlock() { Text = "Contenido deueva pestaña" };
            mainTabService.OpenTab("NPrueba", panel);
        }

        private void U_TestBottomPanel_Click(object sender, RoutedEventArgs e) {
            if (Window.GetWindow(this) is MainWindow window) {
                window.TogglePanelB(new Aconcagua.Views.Test.Panels.BottomTestPanel());
            }
        }
    }
}
