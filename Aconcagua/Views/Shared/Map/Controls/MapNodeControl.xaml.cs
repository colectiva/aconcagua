using System.Windows.Controls;
using System.Windows.Media;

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
