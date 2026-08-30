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

namespace Aconcagua.Views.Shared.Map.Controls {
    public partial class MapNodeControl : UserControl {
        public MapNodeControl() {
            InitializeComponent();
        }

        private bool _isSelected;
        public bool IsSelected {
            get { return _isSelected; }
            set {
                _isSelected = value;
                MainEllipse.Fill = _isSelected ? Brushes.White : Brushes.DarkBlue;
                MainEllipse.Stroke = _isSelected ? Brushes.DarkBlue : Brushes.White;
            }
        }
    }
}
