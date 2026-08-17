using Aconcagua.Services;
using GMap.NET;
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

namespace Aconcagua.Views.Test {
    /// <summary>
    /// Interaction logic for TestWindow.xaml
    /// </summary>
    public partial class TestWindow : Window {

        private CompanyService companyService;

        public TestWindow(CompanyService _companyService) {
            InitializeComponent();
            this.companyService = _companyService;
            this.MiCompanySelector.LoadDataAsync(companyService);
        }
        private void MiCompanySelector_OnCompanySelected(object sender, Models.Company e) {
            TestValue.Text = e.Name;
        }
    }
}
