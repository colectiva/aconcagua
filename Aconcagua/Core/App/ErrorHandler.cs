using Aconcagua.Core.Network;
using Aconcagua.Models.Api;
using Aconcagua.Views;
using System;
using System.Collections.Generic;
using System.Net;
using System.Text;
using System.Windows;
using Xceed.Wpf.Toolkit;
using MessageBox = Xceed.Wpf.Toolkit.MessageBox;

namespace Aconcagua.Core.App {
    public static class ErrorHandler {

        public static Action<ApiFatalErrorResponse> Default() {
            return (fatalError) => {
                MessageBox.Show($"{fatalError.Message}", "Error", System.Windows.MessageBoxButton.OK, System.Windows.MessageBoxImage.Error);
            };
        }


        public static Action<ApiFatalErrorResponse> Detailed(string alternativeTitle) {
            return (fatalError) => {
                Application.Current.Dispatcher.Invoke(() => {
                    var window = new ErrorWindow(fatalError, new ErrorWindowData() { Title = alternativeTitle });
                    window.ShowDialog();
                });
            };
        }

        public static Action<ApiFatalErrorResponse> Detailed(ErrorWindowData data) {
            return (fatalError) => {
                Application.Current.Dispatcher.Invoke(() => {
                    var window = new ErrorWindow(fatalError, data);
                    window.ShowDialog();
                });
            };
        }

        public static Action<ApiFatalErrorResponse> Detailed(HttpErrorTemplate template) {
            return (fatalError) => {
                Application.Current.Dispatcher.Invoke(() => {
                    var data = fatalError.Status != null 
                        ? template.With(fatalError).Get(fatalError.Status.Value) 
                        : template.With(fatalError).GetLocalError();

                    var window = new ErrorWindow(fatalError, data);
                    window.ShowDialog();
                });
            };
        }

        public static Action<ApiFatalErrorResponse> Detailed() {
            return Detailed(HttpErrorTemplate.Default());
        }

    }
}
