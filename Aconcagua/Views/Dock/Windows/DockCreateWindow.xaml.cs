using Aconcagua.Services.Classic;
using Aconcagua.Views.Controls;
using GMap.NET;
using Microsoft.Extensions.DependencyInjection;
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

namespace Aconcagua.Views.Dock {
    /// <summary>
    /// Interaction logic for DockCreateWindow.xaml
    /// </summary>
    public partial class DockCreateWindow : Window {

        public DockCreateWindow(PointLatLng position) {
            InitializeComponent();
            var form = new DockCreateForm(position);

            form.positionControl.Coordinate = position; 

            form.OnSaveSuccess += (s, e) => {
                DialogResult = true;
                Close();
            };

            form.OnCancel += (s, e) => {
                DialogResult = false;
                Close();
            };

            ContainerGrid.Children.Add(form);
        }
    }
}
