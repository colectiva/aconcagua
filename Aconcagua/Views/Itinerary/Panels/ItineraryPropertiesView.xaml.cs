using Aconcagua.Core.App;
using Aconcagua.Services.Api;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;

namespace Aconcagua.Views.Itinerary {

    public partial class ItineraryPropertiesView : UserControl {

        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler ReloadStopoversRequested;
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;
        public ItineraryPropertiesView() {
            InitializeComponent();
        }

        public void Load(Models.Classic.Itinerary data) {

            var items = new[] {
                new { Category = "Itinerario", Name = "Nombre", Value = data.Name },
                new { Category = "Itinerario", Name = "Descripción", Value = data.Description.ToString() },
                new { Category = "Itinerario", Name = "ID", Value = data.Id.ToString() },
                new { Category = "Punto de partida", Name = "ID", Value = data.Dock.Id.ToString() },
                new { Category = "Punto de partida", Name = "Nombre", Value = data.Dock.Name.ToString() },
                new { Category = "Punto de partida", Name = "Coordenadas", Value = Culture.prettyPrintCoords(data.Dock.Position) },
                new { Category = "Origen", Name = "Fecha de creación", Value = data.CreatedAt.ToLongDateString() },
                new { Category = "Origen", Name = "Última modificación", Value = data.UpdatedAt.ToLongDateString() }
            };

            var view = new ListCollectionView(items);
            view.GroupDescriptions.Add(new PropertyGroupDescription("Category"));

            PropList.ItemsSource = view;
        }

        public void Unload() {
            var items = new List<Models.Classic.Route>();
            var view = new ListCollectionView(items);

            PropList.ItemsSource = view;
        }

        private void Hyperlink_Click(object sender, RoutedEventArgs e) {
            ReloadStopoversRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Button_Click(object sender, RoutedEventArgs e) {

        }

        private void EditBtn_Click(object sender, RoutedEventArgs e) {
            EditRequested?.Invoke(this, EventArgs.Empty);
        }

        private void DelBtn_Click(object sender, RoutedEventArgs e) {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
