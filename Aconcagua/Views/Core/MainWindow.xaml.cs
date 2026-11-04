using Aconcagua.Core.App;
using Aconcagua.Models.Api;
using Aconcagua.Services.Api;
using Aconcagua.Services.Map;
using Aconcagua.Views;
using Aconcagua.Views.Dock;
using Aconcagua.Views.Shared;
using Aconcagua.Views.Shared.Map;
using System.Windows;
using System.Windows.Controls;

namespace Aconcagua {
    public partial class MainWindow : Window, LoggableWindow {

        public readonly MarkerDesignRepository _markerRepository;
        private readonly StatusLogger s;
        private readonly MapFunService _funService;
        private readonly MapService _mapService;
        private readonly TaskQueueService _taskQueueService;
        private readonly MainTabService mainTabService;

        TextBlock LoggableWindow.LogText => this.LogText;

        public MainWindow(
            MapService mapService,
            MarkerDesignRepository markerRepository,
            MapFunService fs,
            TaskQueueService taskQueueService,
            MainTabService mainTabService
        ) {
            InitializeComponent();
            _mapService = mapService;
            _mapService.Init(MapControl);
            _funService = fs;
            s = new StatusLogger(this);
            _markerRepository = markerRepository;
            _taskQueueService = taskQueueService;
            //_mos.OnGroupsChanged += (s, e) => RebuildLayersMenu();
            this.TaskProgressGrid.DataContext = _taskQueueService;
            this.mainTabService = mainTabService;
            mainTabService.Init(this.MainTabControl);
        }


        /* // TODO: Implementar en el menú principal

        [Obsolete] // Menu, Map, Polygon
        private void BtnStartDrawing_Click(object sender, RoutedEventArgs e) {
            _polygonHelper.StartDrawing();
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            s.Log("Modo dibujo activado. Haz clic izquierdo para añadir puntos.");
        }

        [Obsolete] // Menu, Map, Polygon
        private void BtnFinishDrawing_Click(object sender, RoutedEventArgs e) {
            this.EndDrawingPolygon_MenuItem.Visibility = Visibility.Collapsed;
            this.StartDrawingPolygon_MenuItem.Visibility = Visibility.Visible;
            _polygonHelper.FinishDrawing("Zona Norte"); // Puedes abrir un InputBox para pedir el nombre
            s.Log("Polígono guardado.");
        } // */

        private void BtnCancelCurrent_Click(object sender, RoutedEventArgs e) {
            if (sender is Button btn && btn.Tag is TaskInfo task) {
                task.Cancel();
            }
        }

        private async void MenuNewDock_Click(object sender, RoutedEventArgs e) {
            var editWindow = new DockCreateWindow(_mapService.RightClick) {
                Owner = this
            };
            bool? result = editWindow.ShowDialog();
            if (result == true) {
                await _markerRepository.RefreshDocks();
            }
        }

        private async void ContextMenu_getNearestDocksFromLocation(object sender, RoutedEventArgs e) {
            await _funService.findNearbyDocks();
        } 

        public void ShowPanelR0(object content) {
            R1PanelContent.Content = null;
            R1PanelContainer.Visibility = Visibility.Collapsed;
            SidePanelContainer.Visibility = Visibility.Visible;
            SidePanelContent.Content = content;
            UpdatePanelsLayout();
        }

        public void ShowPanelR1(object content) {
            R1PanelContainer.Visibility = Visibility.Visible;
            R1PanelContent.Content = content;
            UpdatePanelsLayout();
        }

        public void ShowPanelB(object content) {
            BPanelContent.Content = content;
            BPanelContainer.Visibility = Visibility.Visible;
            BottomPanelRowDefinition.Height = GridLength.Auto;
        }

        public void TogglePanelB(object content) {
            if (BPanelContainer.Visibility == Visibility.Visible) {
                CloseSidePanel("B");
            } else {
                ShowPanelB(content);
            }
        }

        // Menu
        private void CopyCoords_GMap_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyCoords__GoogleMapStyle();
        }
        // Menu
        private void CopyCoords_Human_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyCoords__HumanStyle();
        }
        // Menu
        private void CopyCoords_Lat_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyLatitude();
        }
        // Menu
        private void CopyCoords_Lon_Click(object sender, RoutedEventArgs e) {
            _mapService.CopyLongitude();
        }

        private async void MapControl_Loaded(object sender, RoutedEventArgs e) {
        }


        public void OpenLoginModal() {
            var credentialManager = new CredentialManager();
            var savedAccounts = credentialManager.LoadAccounts();

            Window windowToOpen;

            if (savedAccounts.Count > 0) {
                windowToOpen = new AccountSelectorWindow();
            } else {
                windowToOpen = new LoginWindow();
            }

            windowToOpen.Owner = this;

            if (windowToOpen.ShowDialog() == true) {
                s.Log("¡Bienvenido! Has iniciado sesión correctamente.");
            }
        }
        
        /* Funcionalidad de capas. Obsoleto tras renovación de menú
         * TODO: Implementar en el menú más adelante.
        [Obsolete]
        private void RebuildLayersMenu() {
            // MenuCapas.Items.Clear(); // #MenuIteme

            var activeGroups = _mos.ActiveGroups.ToList();

            if (!activeGroups.Any()) {
                // MenuCapas.Items.Add(new MenuItem { Header = "(Sin capas activas)", IsEnabled = false });  // #MenuIteme
                return;
            }

            foreach (var groupId in activeGroups) {
                var layerItem = new MenuItem {
                    Header = $"Capa '{groupId}'"
                };

                var deleteSubItem = new MenuItem {
                    Header = "Borrar"
                };

                deleteSubItem.Click += (_s, e) => {
                    _mos.ClearGroup(groupId);
                    s.Log($"Capa '{groupId}' eliminada.");
                };

                layerItem.Items.Add(deleteSubItem);
                // #MenuIteme MenuCapas.Items.Add(layerItem);
            }

            // #MenuIteme MenuCapas.Items.Add(new Separator());

            var clearAllItem = new MenuItem { Header = "Borrar todas las capas" };
            clearAllItem.Click += (_s, e) => {
                _mos.ClearAll();
                s.Log("Se eliminaron todas las capas.");
            };

            // #MenuIteme MenuCapas.Items.Add(clearAllItem);
        }

        //*/
        
        public void UpdatePanelsLayout() {
            bool isTopVisible = SidePanelContainer.Visibility == Visibility.Visible;
            bool isBottomVisible = R1PanelContainer.Visibility == Visibility.Visible;

            if (isTopVisible && isBottomVisible) {
                // AMBOS VISIBLES: Repartir el espacio y mostrar el splitter
                TopRowDefinition.Height = new GridLength(1.5, GridUnitType.Star);
                BottomRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                SplitterRowDefinition.Height = GridLength.Auto;
                VerticalGridSplitter.Visibility = Visibility.Visible;
            } else if (isTopVisible) {
                // SOLO SUPERIOR: Ocupar todo el espacio
                TopRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                BottomRowDefinition.Height = new GridLength(0);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            } else if (isBottomVisible) {
                // SOLO INFERIOR: Ocupar todo el espacio
                TopRowDefinition.Height = new GridLength(0);
                BottomRowDefinition.Height = new GridLength(1.0, GridUnitType.Star);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            } else {
                // NINGUNO VISIBLE
                TopRowDefinition.Height = new GridLength(0);
                BottomRowDefinition.Height = new GridLength(0);
                VerticalGridSplitter.Visibility = Visibility.Collapsed;
            }
        }

        public void CloseSidePanel(string p) {
            if (p == "R0") {
                SidePanelContent.Content = null;
                SidePanelContainer.Visibility = Visibility.Collapsed;
            } else if (p == "R1") {
                R1PanelContainer.Visibility = Visibility.Collapsed;
                R1PanelContent.Content = null;
            } else if (p == "B") {
                BPanelContainer.Visibility = Visibility.Collapsed;
                BPanelContent.Content = null;
                BottomPanelRowDefinition.Height = new GridLength(0);
            }

            UpdatePanelsLayout();
        }

        private void SidePanelContainer_Close(object sender, Views.Shared.Controls.PanelCloseEventArgs e) {
            CloseSidePanel(e.PanelName);
        }

        private void Window_Loaded(object sender, RoutedEventArgs e) {
            // OpenLoginModal();
        }
    }

}