using Aconcagua.Services.Classic;
using Aconcagua.Views.Controls;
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
    public partial class DockEditWindow : Window {
        public DockEditWindow(Models.Classic.Dock _dockData, DockService dockService) {
            InitializeComponent();

            var form = new DockEditForm(_dockData, dockService);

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
