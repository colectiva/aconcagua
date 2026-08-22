using Aconcagua.Models;
using System.Windows;
using System.Windows.Media;

namespace Aconcagua.Views
{
    /// <summary>
    /// Interaction logic for ErrorWindow.xaml
    /// </summary>
    /// 

    public class ErrorWindowData {
        public string Icon { get; set; } = "\uE7BA";
        public string IconColor { get; set; } = "#D98A00";
        public string Title { get; set; } = "Error";
        public string Subtitle { get; set; } = string.Empty;

        public ErrorWindowData() { }
    }

    public partial class ErrorWindow : Window {

        public ApiFatalErrorResponse Error { get; set; } 

        public ErrorWindow(ApiFatalErrorResponse error, ErrorWindowData template) {
            InitializeComponent();
            this.Error = error;
            var converter = new BrushConverter();
            if (template.Icon != null) this.txtIcon.Text = template.Icon;
            if (template.IconColor != null) this.txtIcon.Foreground = (Brush)converter.ConvertFromString(template.IconColor)!;

            if (template.Title != null) this.txtTitle.Text = template.Title;
            else this.txtTitle.Text = "Error";

            if (template.Subtitle != null) this.txtSubtitle.Text = template.Subtitle;
            else this.txtSubtitle.Text = error.Message??"";

            if (error.Trace != null) {
                this.txtFullError.Text = error.PrintFullError();
            } else if (error.Exception != null) { 
                this.txtFullError.Text = error.Exception;
            } else this.txtFullError.Text = "";

        }

        private void btnAccept_Click(object sender, RoutedEventArgs e) {
            this.Close();
        }
    }
}
