using Aconcagua.Views.Branch.Controls;
using System;
using System.Collections.Generic;
using System.ComponentModel;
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

namespace Aconcagua.Views.Itinerary.Controls {
    /// <summary>
    /// Interaction logic for ItinerarySelector.xaml
    /// </summary>
    public partial class ItinerarySelector : UserControl {
        public static readonly DependencyProperty SelectedItineraryProperty =
           DependencyProperty.Register(
               nameof(SelectedItinerary),
               typeof(Models.Classic.Itinerary),
               typeof(ItinerarySelector),
               new FrameworkPropertyMetadata(
                   null,
                   FrameworkPropertyMetadataOptions.BindsTwoWayByDefault,
                   SelectedItineraryChanged));


        public Models.Classic.Itinerary? SelectedItinerary {
            get => (Models.Classic.Itinerary?)GetValue(SelectedItineraryProperty);
            set => SetValue(SelectedItineraryProperty, value);
        }


        public static readonly DependencyProperty SelectedItineraryTextProperty =
            DependencyProperty.Register(
                nameof(SelectedItineraryText),
                typeof(string),
                typeof(ItinerarySelector),
                new PropertyMetadata("Ningún itinerario seleccionado"));


        public string SelectedItineraryText {
            get => (string)GetValue(SelectedItineraryTextProperty);
            private set => SetValue(SelectedItineraryTextProperty, value);
        }


        public static readonly DependencyProperty ButtonTextProperty =
            DependencyProperty.Register(
                nameof(ButtonText),
                typeof(string),
                typeof(ItinerarySelector),
                new PropertyMetadata("Seleccionar"));


        public string ButtonText {
            get => (string)GetValue(ButtonTextProperty);
            private set => SetValue(ButtonTextProperty, value);
        }

        public ItinerarySelector() {
            InitializeComponent();
            UpdateTexts();
        }

        private void UpdateTexts() {

            if (SelectedItinerary == null) {

                SelectedItineraryText =
                    "Ningún itinerario seleccionado";

                ButtonText = "Seleccionar";

            } else {

                SelectedItineraryText =
                    SelectedItinerary.PrettyPrint;

                ButtonText = "Cambiar";
            }
        }


        private static void SelectedItineraryChanged(
            DependencyObject d,
            DependencyPropertyChangedEventArgs e) {
            var control = (ItinerarySelector)d;

            control.UpdateTexts();
            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(SelectedItineraryText)));

            control.PropertyChanged?.Invoke(
                control,
                new PropertyChangedEventArgs(nameof(ButtonText)));
        }

        private void SelectButton_Click(object sender, RoutedEventArgs e) {
            var window = new ItinerarySelectorWindow(SelectedItinerary) {
                Owner = Window.GetWindow(this),
                WindowStartupLocation = WindowStartupLocation.CenterOwner
            };

            if (window.ShowDialog() == true) {
                SelectedItinerary = window.SelectedItinerary;
            }
        }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
