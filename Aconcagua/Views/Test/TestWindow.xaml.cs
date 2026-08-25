using Aconcagua.Models.Classic;
using Aconcagua.Services.Classic;
using GMap.NET;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace Aconcagua.Views.Test {
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window, INotifyPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        // 2. Método auxiliar para notificar los cambios
        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }

        private Availability _disponibilidadRuta = new Availability("LMXJV"); // Inicia cargado con Lunes a Viernes

        public Availability DisponibilidadRuta {
            get => _disponibilidadRuta;
            set {
                _disponibilidadRuta = value;
                OnPropertyChanged(nameof(DisponibilidadRuta));
            }
        }

        // Ejemplo para leer la cadena final formateada (e.g. "LMXJVSF")
        public void GuardarRuta() {
            string codigoRaw = DisponibilidadRuta.Raw;
            //TestValue.Text = codigoRaw;
            this.avie.Value = DisponibilidadRuta;
        }

        private CompanyService companyService;

        public TestWindow(CompanyService _companyService) {
            InitializeComponent();
            this.companyService = _companyService;
            DataContext = this;
        }


        private void MiCompanySelector_OnCompanySelected(object sender, Models.Classic.Company e) {
            //TestValue.Text = e.Name;
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            GuardarRuta();
        }
    }
}
