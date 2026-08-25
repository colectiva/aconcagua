using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Core.App {
    public class ShareHelper {

        private readonly StatusLogger? logger;

        public ShareHelper(StatusLogger? logger) {
            this.logger = logger;
        }
        public ShareHelper(): this(null) {  }

        public void Copy(string text) {
            try {
                System.Windows.Clipboard.SetText(text);
                logger?.Log("Texto copiado al portapapeles.");
            } catch (Exception ex) {
                logger?.Log($"Error al copiar al portapapeles: {ex.Message}");
            }
        }


    }
}
