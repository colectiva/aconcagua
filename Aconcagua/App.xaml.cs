using Aconcagua.Services;
using Aconcagua.Views;
using Aconcagua.Views.Itinerary;
using Aconcagua.Views.Test;
using Microsoft.Extensions.DependencyInjection;
using System.Configuration;
using System.Data;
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

            services.AddSingleton<IAuthService, AuthService>();


            // 1. Registrar servicios
            // AddHttpClient administra automáticamente el ciclo de vida de los sockets
            services.AddHttpClient<IDockService, DockService>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<IItineraryService, ItineraryService>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });
            services.AddHttpClient<IAuthService, AuthService>(client => {
                client.BaseAddress = new Uri("http://localhost:8000/");
            });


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
