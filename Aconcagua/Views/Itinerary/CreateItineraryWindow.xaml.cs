using Aconcagua.Models;
using Aconcagua.Services;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Diagnostics;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for CreateItineraryWindow.xaml
    /// </summary>
    public partial class CreateItineraryWindow : Window, INotifyPropertyChanged {

        private readonly ItineraryService _itineraryService;
        private Models.Dock dock;
        private int? existingId { get; set; } = null;
        
        public ItineraryDto? CreatedItinerary { get; private set; }

        public event PropertyChangedEventHandler PropertyChanged;

        private bool _isBusy;
        public bool IsBusy {
            get => _isBusy;
            set {
                _isBusy = value;
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsBusy)));
                PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(IsNotBusy)));
            }
        }

        public bool IsNotBusy => !IsBusy;
        public CreateItineraryWindow(Models.Dock dock, ItineraryService itineraryService) {
            InitializeComponent();
            DataContext = this;
            this._itineraryService = itineraryService;
            this.dock = dock;
            this.dockNameTxt.Text = $"Punto de partida: {dock.Name}";
        }

        public CreateItineraryWindow(int itinerary, ItineraryService itineraryService) {
            InitializeComponent();
            DataContext = this;
            this._itineraryService = itineraryService;
            this.dockNameTxt.Text = "";
            this.existingId = itinerary;
            this.Title = "Actualizar itinerario";
            loadItineraryData();
        }

        private async void loadItineraryData() {
            Debug.WriteLine($"loadItineraryData in CIWindow: id is {existingId}");
            if (this.existingId == null) { return; }
            this.IsBusy = true;
            var data = await this._itineraryService.findById(this.existingId??0);
            if(data == null) {
                DialogResult = false;
                return;
            }
            dockNameTxt.Text = $"Punto de partida: Muelle #{data.DockId}";
            nameTxt.Text = data.Name;
            Debug.WriteLine($"loadItineraryData in CIWindow: name is {data.Name}");
            descriptionTxt.Text = data.Description;
            Debug.WriteLine($"loadItineraryData in CIWindow: description is {data.Description}");
            this.IsBusy = false;
        }

        private bool validateFields() {
            var name = nameTxt.Text;
            var description = descriptionTxt.Text;
            if (this.dock == null) {
                MessageBox.Show("No hay punto de partida. Cierre la ventana y vuelva a abrirla. ");
                return false;
            }
            if(name.IsWhiteSpace() || String.IsNullOrEmpty(name)) {
                MessageBox.Show("Debe escribir un nombre. ");
                return false;
            }
            return true;
        }

        public async void create() {

            if (!validateFields()) return;
            IsBusy = true;
            var name = nameTxt.Text;
            var description = descriptionTxt.Text;
            ItineraryDto? r = await _itineraryService.create(dock.Id, name, description);
            if (r != null) {
                CreatedItinerary = r;
                DialogResult = true;

            } else {
                MessageBox.Show("Hubo un error al intentar crear el itinerario. Intente de nuevo más tarde. ");
            }
            IsBusy = false;
        }

        public async void modify() {
            if (existingId == null) return;
            if (!validateFields()) return;
            IsBusy = true;
            var name = nameTxt.Text;
            var description = descriptionTxt.Text;
            ItineraryDto? r = await _itineraryService.edit(existingId.Value, dock.Id, name, description);
            if (r != null) {
                CreatedItinerary = r;
                DialogResult = true;

            } else {
                MessageBox.Show("Hubo un error al intentar modificar el itinerario. Intente de nuevo más tarde. ");
            }
            IsBusy = false;
        }

        private async void createBtn_Click(object sender, RoutedEventArgs e) {
            if (existingId == null) create(); else modify();
        }

        private void cancelBtn_Click(object sender, RoutedEventArgs e) {
            DialogResult = false;
        }
    }
}
