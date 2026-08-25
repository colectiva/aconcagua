using Aconcagua.Models.Classic;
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
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace Aconcagua.Views.Route {
    /// <summary>
    /// Interaction logic for AvailabilityViewer.xaml
    /// </summary>
    public partial class AvailabilityViewer : UserControl, INotifyPropertyChanged {

        public event PropertyChangedEventHandler? PropertyChanged;

        protected void OnPropertyChanged([CallerMemberName] string? propertyName = null) {
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
        }
        public static readonly DependencyProperty ValueProperty =
            DependencyProperty.Register(
                nameof(Value),
                typeof(Availability),
                typeof(AvailabilityViewer),
                new PropertyMetadata(null, OnValueChanged));

        public Availability Value {
            get => (Availability)GetValue(ValueProperty);
            set => SetValue(ValueProperty, value);
        }

        public AvailabilityViewer() {
            InitializeComponent();
        }

        private static void OnValueChanged(DependencyObject d, DependencyPropertyChangedEventArgs e) {
            if (d is AvailabilityViewer control) {
                if (e.OldValue is Availability oldVal) {
                    oldVal.PropertyChanged -= control.OnAvailabilityChanged;
                }

                if (e.NewValue is Availability newVal) {
                    newVal.PropertyChanged += control.OnAvailabilityChanged;
                }

                control.UpdateText();
            }
        }

        private void OnAvailabilityChanged(object? sender, PropertyChangedEventArgs e) {
            UpdateText();
        }

        private void UpdateText() {
            if (Value == null || string.IsNullOrEmpty(Value.Raw)) {
                TxtAvailability.Text = "Sin días definidos";
                return;
            }

            TxtAvailability.Text = FormatAvailability(Value);
        }

        private string FormatAvailability(Availability a) {
            List<string> dias = new List<string>();
            if (a.Monday) dias.Add("Lun.");
            if (a.Tuesday) dias.Add("Mar.");
            if (a.Wednesday) dias.Add("Mié.");
            if (a.Thursday) dias.Add("Jue.");
            if (a.Friday) dias.Add("Vie.");
            if (a.Saturday) dias.Add("Sáb.");
            if (a.Sunday) dias.Add("Dom.");
            if (a.Holiday) dias.Add("Feriados");

            return string.Join(", ", dias);
        }
    }
}
