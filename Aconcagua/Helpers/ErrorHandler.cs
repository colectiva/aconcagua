using Aconcagua.Models;
using System;
using System.Collections.Generic;
using System.Text;
using Xceed.Wpf.Toolkit;

namespace Aconcagua.Helpers {
    public static class ErrorHandler {

        public static Action<ApiFatalErrorResponse> Default() {
            return (fatalError) => {
                MessageBox.Show($"{fatalError.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            };
        }

    }
}
