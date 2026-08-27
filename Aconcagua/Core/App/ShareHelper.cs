using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Core.App {
    public class ShareHelper {


        public ShareHelper() {
            //this.logger = logger;
        }

        public void Copy(string text) {
            try {
                System.Windows.Clipboard.SetText(text);
                //logger?.Log("Texto copiado al portapapeles.");
            } catch (Exception ex) {
                //logger?.Log($"Error al copiar al portapapeles: {ex.Message}");
            }
        }


    }
}
