using Aconcagua.Models;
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

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for RoutePropertiesView.xaml
    /// </summary>
    public partial class RoutePropertiesView : UserControl {

        public event EventHandler EditRequested;
        public event EventHandler DeleteRequested;
        public event EventHandler ReloadSchedulesRequested;

        public RoutePropertiesView() {
            InitializeComponent();
        }

        public void Load(Models.Route data) {

            var items = new[] {
                // new { Category = "Descripción", Name = "Descripción", Value = "Ruta a la montaña" },
                new { Category = "Descripción", Name = "Nombre", Value = data.Name },
                new { Category = "Descripción", Name = "Descripción", Value = data.Description },
                new { Category = "Descripción", Name = "ID", Value = data.Id.ToString() },
                new { Category = "Descripción", Name = "Disponibilidad", Value = data.Availability.ToString() },
                new { Category = "Empresa", Name = "Nombre", Value = data.Company.Name },
                new { Category = "Empresa", Name = "Núm. de teléfono", Value = data.Company.Phone },
                new { Category = "Empresa", Name = "Sitio web", Value = data.Company.Website },
                new { Category = "Empresa", Name = "ID", Value = data.Company.Id.ToString() },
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
        private void BtnEdit_Click(object sender, RoutedEventArgs e) {
            EditRequested?.Invoke(this, EventArgs.Empty);
        }

        private void BtnDelete_Click(object sender, RoutedEventArgs e) {
            DeleteRequested?.Invoke(this, EventArgs.Empty);
        }

        private void Hyperlink_Reload_Click(object sender, RoutedEventArgs e) {
            ReloadSchedulesRequested?.Invoke(this, EventArgs.Empty);
        }
    }
}
