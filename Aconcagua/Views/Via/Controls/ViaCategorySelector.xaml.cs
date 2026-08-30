using Aconcagua.Models.Map;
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

namespace Aconcagua.Views.Via.Controls {
    /// <summary>
    /// Interaction logic for ViaCategorySelector.xaml
    /// </summary>
    public partial class ViaCategorySelector : UserControl {

        public static readonly DependencyProperty SelectedCategoryProperty =
            DependencyProperty.Register(
                nameof(SelectedCategory),
                typeof(ViaCategory),
                typeof(ViaCategorySelector),
                new PropertyMetadata(ViaCategory.RIVER));

        public ViaCategory SelectedCategory {
            get => (ViaCategory)GetValue(SelectedCategoryProperty);
            set => SetValue(SelectedCategoryProperty, value);
        }

        public ViaCategorySelector() {
            InitializeComponent();
            ComboCategory.ItemsSource = Enum.GetValues(typeof(ViaCategory));
        }
    }
}
