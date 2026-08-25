using Aconcagua.Models.Classic;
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
    /// Interaction logic for AvailabilitySelector.xaml
    /// </summary>
    public partial class AvailabilitySelector : UserControl {
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(Availability),
                typeof(AvailabilitySelector),
                new FrameworkPropertyMetadata(null, FrameworkPropertyMetadataOptions.BindsTwoWayByDefault));

        public Availability Value {
            get => (Availability)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public AvailabilitySelector() {
            InitializeComponent();
            // Si no recibe un valor desde afuera, inicializa uno por defecto
            if (Value == null) Value = new Availability();
        }
    }
}
