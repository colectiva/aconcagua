using Aconcagua.Models;
using Aconcagua.Services;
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
using System.Windows.Shapes;

namespace Aconcagua.Views.Itinerary {
    /// <summary>
    /// Interaction logic for ItineraryPropertiesWindow.xaml
    /// </summary>
    public partial class ItineraryPropertiesWindow : Window {

        public ItineraryPropertiesWindow(Models.Itinerary data, ItineraryService itineraryService) {
            InitializeComponent();
            // this.Title = "Propie";
            propertiesView.Load(data);
        }

    }
}
