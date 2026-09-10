using Microsoft.Win32;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;

namespace Aconcagua {
    public class FileExtensionAssociation {

        [DllImport("shell32.dll", CharSet = CharSet.Auto, SetLastError = true)]
        public static extern void SHChangeNotify(uint wEventId, uint uFlags, IntPtr dwItem1, IntPtr dwItem2);

        public static void RegisterFileAssociation() {
            string extension = ".tnet";
            string progId = "Aconcagua.TnetFile";
            string appPath = Process.GetCurrentProcess().MainModule.FileName;

            using (RegistryKey key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{extension}")) {
                key.SetValue(null, progId);
            }

            using (RegistryKey key = Registry.CurrentUser.CreateSubKey($@"Software\Classes\{progId}")) {
                key.SetValue(null, "Transport Network File");

                using (RegistryKey iconKey = key.CreateSubKey("DefaultIcon")) {
                    string iconPath = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "tnet.ico");

                    iconKey.SetValue(null, $"{iconPath},0");
                }

                using (RegistryKey cmdKey = key.CreateSubKey(@"shell\open\command")) {
                    cmdKey.SetValue(null, $"\"{appPath}\" \"%1\"");
                }
            }

            SHChangeNotify(0x08000000, 0x0000, IntPtr.Zero, IntPtr.Zero);
        }
    }
}
