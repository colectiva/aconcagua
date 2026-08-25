using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;

namespace Aconcagua.Core.App {
    public class SavedAccount {
        public string Email { get; set; } = "";
        public string Password { get; set; } = ""; // Idealmente encriptado
        public string BaseUrl { get; set; } = "";
    }

    public class CredentialManager {
        private readonly string _filePath;

        public CredentialManager() {
            // Guarda el archivo en AppData/Roaming/Aconcagua/accounts.json
            string folder = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "Aconcagua");
            Directory.CreateDirectory(folder);
            _filePath = Path.Combine(folder, "accounts.json");
        }

        public List<SavedAccount> LoadAccounts() {
            if (!File.Exists(_filePath)) return new List<SavedAccount>();
            try {
                string json = File.ReadAllText(_filePath);
                return JsonSerializer.Deserialize<List<SavedAccount>>(json) ?? new List<SavedAccount>();
            } catch {
                return new List<SavedAccount>();
            }
        }

        public void SaveAccount(SavedAccount newAccount) {
            var accounts = LoadAccounts();

            // Si ya existe la cuenta en esa URL, la actualizamos
            var existing = accounts.FirstOrDefault(a => a.Email == newAccount.Email && a.BaseUrl == newAccount.BaseUrl);
            if (existing != null) {
                existing.Password = newAccount.Password;
            } else {
                accounts.Add(newAccount);
            }

            string json = JsonSerializer.Serialize(accounts, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(_filePath, json);
        }
    }
}