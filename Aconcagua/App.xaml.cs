using Aconcagua.Services.Api;
using Aconcagua.Services.Api.Impl;
using Aconcagua.Services.Classic;
using Aconcagua.Services.Classic.Impl;
using Aconcagua.Services.Map;
using Aconcagua.Services.Map.Impl;
using Aconcagua.ViewModels.Core;
using Aconcagua.Views;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Shared.Map;
using Aconcagua.Views.Shared.Map.Impl;
using Aconcagua.Views.Test;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
using System.Net.Http;
using System.Windows;

namespace Aconcagua {
    /// <summary>
    /// Interaction logic for App.xaml
    /// </summary>
    public partial class App : Application {
        public static IServiceProvider ServiceProvider { get; private set; }

        protected override void OnStartup(StartupEventArgs e) {
            base.OnStartup(e);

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
            services.AddSingleton<MarkerDesignRepository>();
            services.AddSingleton<ViaLocalController>();
            services.AddSingleton<PointLocalManagerImpl>();
            services.AddSingleton<BackupViewModel>();
            services.AddSingleton<TransportNetworkFileManager>();
            services.AddSingleton<MapFunService, MapFunServiceImpl>();

            // 3. Registrar el resto de los servicios. 
            services.AddHttpClient<BackupService, BackupServiceImpl>();
            services.AddHttpClient<DockService, DockServiceImpl>();
            services.AddHttpClient<ItineraryService, ItineraryServiceImpl>();
            services.AddHttpClient<CompanyService, CompanyServiceImpl>();
            services.AddHttpClient<RouteService, RouteServiceImpl>();
            services.AddHttpClient<QueryService, QueryServiceImpl>();
            services.AddHttpClient<SecurityService, SecurityServiceImpl>();
            services.AddHttpClient<ViaService, ViaServiceImpl>();
            services.AddHttpClient<PointService, PointServiceImpl>();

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
            services.AddTransient<MainWindow>();
            services.AddTransient<LoginWindow>();
            services.AddTransient<TestWindow>();
            // services.AddTransient<ItineraryListWindow>();

            ServiceProvider = services.BuildServiceProvider();

            // 3. Mostrar la ventana principal resuelta por el contenedor
            var mainWindow = ServiceProvider.GetRequiredService<MainWindow>();
            mainWindow.Show();
        }
    }

}
