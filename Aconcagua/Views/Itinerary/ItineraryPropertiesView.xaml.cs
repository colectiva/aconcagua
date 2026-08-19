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

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for ItineraryPropertiesView.xaml
    /// </summary>
    public partial class ItineraryPropertiesView : UserControl {

        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler ReloadStopoversRequested;
        public ItineraryPropertiesView() {
            InitializeComponent();
        }

        public void Load(Models.ItineraryDto data) {

            var items = new[] {
                // new { Category = "Descripción", Name = "Descripción", Value = "Ruta a la montaña" },
                new { Category = "Registro", Name = "Nombre", Value = data.Name },
                new { Category = "Registro", Name = "Description", Value = data.Description.ToString() },
                new { Category = "Registro", Name = "ID", Value = data.Id.ToString() },
                new { Category = "Punto de partida", Name = "ID del muelle", Value = data.DockId.ToString() },
                new { Category = "Origen", Name = "Fecha de creación", Value = data.CreatedAt.ToLongDateString() },
                new { Category = "Origen", Name = "Última modificación", Value = data.UpdatedAt.ToLongDateString() }
            };

            // Agrupamos por la propiedad "Category"
            var view = new ListCollectionView(items);
            view.GroupDescriptions.Add(new PropertyGroupDescription("Category"));

            PropList.ItemsSource = view;
        }

        public void Unload() {
            var items = new List<Models.Route>();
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
