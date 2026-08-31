using Aconcagua.Services.Api;
using Aconcagua.Services.Classic;
using Microsoft.Extensions.DependencyInjection;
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
        private readonly TaskQueueService tq = Aconcagua.App.ServiceProvider.GetService<TaskQueueService>()!;

        private Models.Classic.Dock dock;
        private int? existingId { get; set; } = null;
        
        public Models.Classic.Itinerary? CreatedItinerary { get; private set; }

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
        public CreateItineraryWindow(Models.Classic.Dock dock) {
            InitializeComponent();
            DataContext = this;
            this._itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;
            this.dock = dock;
            this.dockNameTxt.Text = $"Punto de partida: {dock.Name}";
        }

        public CreateItineraryWindow(int itinerary) {
            InitializeComponent();
            DataContext = this;
            this._itineraryService = Aconcagua.App.ServiceProvider.GetService<ItineraryService>()!;
            this.dockNameTxt.Text = "";
            this.existingId = itinerary;
            this.Title = "Actualizar itinerario";
            loadItineraryData();
        }

        private async void loadItineraryData() {
            Debug.WriteLine($"loadItineraryData in CIWindow: id is {existingId}");
            if (this.existingId == null) { return; }
            this.IsBusy = true;

            await tq.RunTaskAsync("Descargando información de itinerario", async (p, t) => {
                await _itineraryService
                .SpringFind(this.existingId ?? 0)
                .WithCancellation(t)
                .ReportProgress(p)
                .Ok(data => {
                    if (data == null) { DialogResult = false; return; }
                    this.dock = data.Dock;
                    dockNameTxt.Text = $"Punto de partida: {data.Dock.Name}";
                    nameTxt.Text = data.Name;
                    descriptionTxt.Text = data.Description;
                })
                .RunAsync();
            });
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

            await _itineraryService
                .SpringCreate(dock.Id, name, description)
                .Ok(r => {
                    CreatedItinerary = r;
                    DialogResult = true;
                })
                .Debug()
                .RunAsync();
            IsBusy = false;
        }

        public async void modify() {
            if (existingId == null) return;
            if (!validateFields()) return;
            IsBusy = true;
            var name = nameTxt.Text;
            var description = descriptionTxt.Text;

            await _itineraryService
                .SpringUpdate(existingId.Value, dock.Id, name, description)
                .Ok(r => {
                    CreatedItinerary = r;
                    DialogResult = true;
                })
                .RunAsync();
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
