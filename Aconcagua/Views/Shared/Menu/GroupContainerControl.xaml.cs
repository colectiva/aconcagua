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

namespace Aconcagua.Views.Shared.Menu {
    /// <summary>
    /// Interaction logic for GroupContainerControl.xaml
    /// </summary>
    [Obsolete]
    public partial class GroupContainerControl : ContentControl {

        public static readonly DependencyProperty HeaderProperty =
            DependencyProperty.Register(
                nameof(Header),
                typeof(string),
                typeof(GroupContainerControl),
                new PropertyMetadata(string.Empty));

        public string Header {
            get => (string)GetValue(HeaderProperty);
            set => SetValue(HeaderProperty, value);
        }

        public static readonly DependencyProperty InnerContentProperty =
            DependencyProperty.Register(
                nameof(InnerContent),
                typeof(object),
                typeof(GroupContainerControl),
                new PropertyMetadata(null));

        public object InnerContent {
            get => GetValue(InnerContentProperty);
            set => SetValue(InnerContentProperty, value);
        }

        public GroupContainerControl() {
            InitializeComponent();
        }
    }
}
