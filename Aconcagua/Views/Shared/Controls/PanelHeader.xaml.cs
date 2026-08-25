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

namespace Aconcagua.Views.Shared.Controls {
    /// <summary>
    /// Interaction logic for PanelHeader.xaml
    /// </summary>
    public partial class PanelHeader : UserControl {

        public static readonly DependencyProperty TitleProperty =
            DependencyProperty.Register(
                nameof(Title),
                typeof(string),
                typeof(PanelHeader),
                new PropertyMetadata(string.Empty));

        public string Title {
            get => (string)GetValue(TitleProperty);
            set => SetValue(TitleProperty, value);
        }

        public string Panel {
            get => (string)GetValue(PanelProperty); 
            set => SetValue(PanelProperty, value);
        }

        public static readonly DependencyProperty PanelProperty =
            DependencyProperty.Register(
                nameof(Panel),
                typeof(string),
                typeof(PanelHeader),
                new PropertyMetadata(string.Empty)
        );



        public static readonly RoutedEvent CloseEvent =
            EventManager.RegisterRoutedEvent(
                nameof(Close),
                RoutingStrategy.Bubble,
                typeof(EventHandler<PanelCloseEventArgs>),
                typeof(PanelHeader));

        public event EventHandler<PanelCloseEventArgs> Close {
            add => AddHandler(CloseEvent, value);
            remove => RemoveHandler(CloseEvent, value);
        }

        public PanelHeader() {
            InitializeComponent();
        }

        private void Button_Click(object sender, RoutedEventArgs e) {
            RaiseEvent(new PanelCloseEventArgs(CloseEvent, Panel));
        }
    }
    public class PanelCloseEventArgs : RoutedEventArgs {
        public string PanelName { get; }

        public PanelCloseEventArgs(RoutedEvent routedEvent, string panelName)
            : base(routedEvent) {
            PanelName = panelName;
        }
    }

}
