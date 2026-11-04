using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Classic.Hydrology;
using Aconcagua.Services.Classic.Hydrology.Impl;
using Aconcagua.Services.Classic.Impl;
using Aconcagua.Services.Map;
using Aconcagua.Services.Map.Impl;
using Aconcagua.ViewModels.Core;
using Aconcagua.ViewModels.Departures;
using Aconcagua.Views;
using Aconcagua.Views.Core;
using Aconcagua.Views.Core.Theme;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Shared;
using Aconcagua.Views.Shared.Map;
using Aconcagua.Views.Shared.Map.Impl;
using Aconcagua.Views.Test;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Diagnostics;
using System.IO;
using System.Net.Http;
using System.Windows;
using System.Windows.Media;

namespace Aconcagua {
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application {
        public static IServiceProvider ServiceProvider { get; private set; }

        private static string? _startupFilePath;
        public static string? StartupFilePath {
            get { return _startupFilePath; }
            set {
                _startupFilePath = value;
                if (!string.IsNullOrEmpty(value)) {
                    App.OnFileOpened?.Invoke(null, value);
                }
            }
        }

        public static event EventHandler<string>? OnFileOpened;

        protected override void OnStartup(StartupEventArgs e) {
            base.OnStartup(e);

            try {
                FileExtensionAssociation.RegisterFileAssociation();
            } catch (Exception ex) {
                Debug.WriteLine($"Fallo al registrar extensión: {ex.Message}");
            }

            if (e.Args.Length > 0) {
                string path = e.Args[0].Trim('"');

                if (File.Exists(path)) {
                    StartupFilePath = path;
                }
            }

            var services = new ServiceCollection();

            // services.AddSingleton<AuthService, AuthServiceImpl>();

            services.AddSingleton<AuthService, AuthServiceImpl>(provider => {
                var factory = provider.GetRequiredService<IHttpClientFactory>();
                var client = factory.CreateClient();
                return new AuthServiceImpl(client);
            });

            services.AddSingleton<TaskQueueService, TaskQueueServiceImpl>();
            services.AddSingleton<MapService, MapServiceImpl>();
            services.AddSingleton<MapOverlayService, MapOverlayServiceImpl>();
            services.AddSingleton<ItineraryLocalRepository>();
            services.AddSingleton<RouteLocalRepository>();
            services.AddSingleton<LocalMapRepository>();
            services.AddSingleton<MarkerDesignRepository>();
            services.AddSingleton<NetworkStationLocalManager, NetworkStationLocalManagerImpl>();
            services.AddSingleton<BranchLocalManager, BranchLocalManagerImpl>();
            services.AddSingleton<ViaLocalController>();
            services.AddSingleton<PointLocalManagerImpl>();
            services.AddSingleton<BackupViewModel>();
            services.AddSingleton<DeparturesViewModel>();
            services.AddSingleton<MainTabService>();
            services.AddSingleton<TransportNetworkFileManager>();
            services.AddSingleton<MapFunService, MapFunServiceImpl>();

            // 3. Registrar el resto de los servicios. 
            services.AddHttpClient<BackupService, BackupServiceImpl>();
            services.AddHttpClient<BranchService, BranchServiceImpl>();
            services.AddHttpClient<DockService, DockServiceImpl>();
            services.AddHttpClient<DailyOperationService, DailyOperationServiceImpl>();
            services.AddHttpClient<ItineraryService, ItineraryServiceImpl>();
            services.AddHttpClient<CompanyService, CompanyServiceImpl>();
            services.AddHttpClient<RouteService, RouteServiceImpl>();
            services.AddHttpClient<QueryService, QueryServiceImpl>();
            services.AddHttpClient<SecurityService, SecurityServiceImpl>();
            services.AddHttpClient<ViaService, ViaServiceImpl>();
            services.AddHttpClient<PointService, PointServiceImpl>();
            services.AddHttpClient<NetworkSourceService, NetworkSourceServiceImpl>();
            services.AddHttpClient<NetworkStationService, NetworkStationServiceImpl>();
            services.AddHttpClient<TideService, TideServiceImpl>();

            /* 
            // 1. Registrar servicios
            // AddHttpClient administra automáticamente el ciclo de vida de los sockets
            services.AddHttpClient<DockService, DockServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<ItineraryService, ItineraryServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<AuthService, AuthServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<CompanyService, CompanyServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<RouteService, RouteServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<QueryService, QueryServiceImpl>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            }); // */


            // 2. Registrar Ventanas/Views
            services.AddTransient<SplashWindow>();
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<TestWindow>();
            services.AddTransient<DepartureWindow>();
            // services.AddTransient<ItineraryListWindow>();


            ServiceProvider = services.BuildServiceProvider();


            // Lanzar servicios autónomos:
            var _branchLocalManager = ServiceProvider.GetService<BranchLocalManager>();

            UpdateAccentResources();

            AccentColorService.AccentColorChanged += (_, _) => {
                Dispatcher.Invoke(UpdateAccentResources);
            };


            // Ventana principal
            var mainWindow = ServiceProvider.GetRequiredService<SplashWindow>();
            mainWindow.Show();

            var fileManager = ServiceProvider.GetRequiredService<TransportNetworkFileManager>();

            if (e.Args.Length > 0) {
                string path = e.Args[0].Trim('"');

                if (File.Exists(path)) {
                    StartupFilePath = path;
                }
            }

        }
        private void UpdateAccentResources() {
            Resources["AccentBrush"] =
                new SolidColorBrush(AccentColorService.AccentColor);

            Resources["AccentLightBrush"] =
                new SolidColorBrush(AccentColorService.AccentLightColor);

            Resources["AccentVeryLightBrush"] =
                new SolidColorBrush(AccentColorService.AccentVeryLightColor);

            Resources["PanelBackground"] =
                new SolidColorBrush(AccentColorService.PanelBackground);

            Resources["OnAccentBrush"] =
                new SolidColorBrush(AccentColorService.OnAccentColor);
        }
    }

}
