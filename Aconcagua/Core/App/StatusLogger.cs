using System;
using System.Collections.Generic;
using System.Text;
using System.Windows.Controls;

namespace Aconcagua.Core.App {
    public interface LoggableWindow {
        TextBlock LogText { get; }

    }
    public class StatusLogger {

        private readonly LoggableWindow w;
        public static int SHORT = 3;
        public static int MEDIUM = 5;
        public static int LONG = 8;
        public StatusLogger(LoggableWindow window) {
            w = window;
        }

        public void Log(string message, int duration) {
            w.LogText.Text = message;
            var timer = new System.Windows.Threading.DispatcherTimer {
                Interval = TimeSpan.FromSeconds(duration)
            };
            timer.Tick += (s, e) => {
                w.LogText.Text = string.Empty;
                timer.Stop();
            };
        }

        public void Log(string message) {
            Log(message, MEDIUM);
        }
        
        public void QuickLog(string message) {
            Log(message, SHORT);
        }

        public void LongLog(string message) {
            Log(message, LONG);
        }

    }
}
