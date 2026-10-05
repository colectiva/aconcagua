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

namespace Aconcagua.Views.Branch.Controls
{
    /// <summary>
    /// Interaction logic for OperationStatusBadge.xaml
    /// </summary>
    public partial class OperationStatusBadge : UserControl
    {
        public OperationStatusBadge()
        {
            InitializeComponent();
        }

        public OperationStatus? Status {
            get => (OperationStatus?)GetValue(StatusProperty);
            set => SetValue(StatusProperty, value);
        }

        public static readonly DependencyProperty StatusProperty =
            DependencyProperty.Register(
                nameof(Status),
                typeof(OperationStatus?),
                typeof(OperationStatusBadge),
                new PropertyMetadata(null));
    }
}
