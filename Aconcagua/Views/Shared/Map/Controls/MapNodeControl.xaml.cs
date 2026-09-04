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

        private bool _isCompact;
        public bool IsCompact {
            get { return _isCompact; }
            set {
                _isCompact = value;
                UpdateAppearance();
            }
        }

        private void UpdateAppearance() {
            if (_isCompact) {
                // Modo compacto
                MainEllipse.Width = 4;
                MainEllipse.Height = 4;
                MainEllipse.StrokeThickness = 0;
                MainEllipse.Fill = IsSelected ? Brushes.White : Brushes.DarkBlue;
                MainEllipse.Opacity = IsSelected ? 1: 0.3;
            } else {
                // Modo normal
                MainEllipse.Width = 12;
                MainEllipse.Height = 12;
                MainEllipse.StrokeThickness = 1;
                MainEllipse.Fill = IsSelected ? Brushes.White : Brushes.DarkBlue;
                MainEllipse.Stroke = IsSelected ? Brushes.DarkBlue : Brushes.White;
                MainEllipse.Opacity = 1;
            }
        }

    }
}
