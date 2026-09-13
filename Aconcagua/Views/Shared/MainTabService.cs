using System;
using System.Collections.Generic;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace Aconcagua.Views.Shared {
    public class MainTabService {
        private TabControl? _tabControl;

        // Inicializamos el servicio con el TabControl de la ventana
        public void Init(TabControl tabControl) {
            _tabControl = tabControl;
        }

        // Abre una nueva pestaña, le pone un contenido (UserControl) y la enfoca
        public TabItem? OpenTab(string title, object content) {
            if (_tabControl == null) return null;

            var tabItem = new TabItem();

            // Construir el encabezado (Header) con un TextBlock y un botón de "Cerrar"
            var headerPanel = new StackPanel { Orientation = Orientation.Horizontal };
            headerPanel.Children.Add(new TextBlock {
                Text = title,
                VerticalAlignment = VerticalAlignment.Center,
                Margin = new Thickness(0, 0, 10, 0)
            });

            var closeBtn = new Button {
                Content = "\xE711", 
                FontFamily = new FontFamily("Segoe MDL2 Assets"),
                FontSize = 10,
                Background = Brushes.Transparent,
                BorderThickness = new Thickness(0),
                VerticalAlignment = VerticalAlignment.Center,
                Padding = new Thickness(4, 2, 4, 2),
                Cursor = System.Windows.Input.Cursors.Hand,
                ToolTip = "Cerrar pestaña"
            };

            closeBtn.Click += (s, e) => {
                _tabControl.Items.Remove(tabItem);
            };

            headerPanel.Children.Add(closeBtn);
            tabItem.Header = headerPanel;

            tabItem.Content = content;

            _tabControl.Items.Add(tabItem);
            _tabControl.SelectedItem = tabItem;

            return tabItem;
        }
    }
}
