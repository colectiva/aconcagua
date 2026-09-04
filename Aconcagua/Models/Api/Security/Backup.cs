using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Text;

namespace Aconcagua.Models.Api.Security {
    public class Backup {
        [JsonProperty("filename")]
        public string Filename { get; set; } = "";
        [JsonProperty("sizeBytes")]
        public long Size { get; set; } = 0;
        [JsonProperty("lastModified")]
        public DateTime LastModified { get; set; } = DateTime.MinValue;

        public Backup() { }
    }

    public class BackupMessage {
        [JsonProperty("message")]
        public string Message { get; set; } = "";
        public BackupMessage() { }
    }
}
