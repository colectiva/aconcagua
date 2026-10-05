using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.Json;
using System.Security.Cryptography;

namespace Aconcagua.Core.App {
    public class SavedAccount {
        public string Email { get; set; } = "";
        public string Password { get; set; } = "";
        public string ProtectedPassword { get; set; } = "";
        public string BaseUrl { get; set; } = "";
    }


    public class AccountStore {
        public List<SavedAccount> Accounts { get; set; } = new();

        public string? LastAccountEmail { get; set; }
        public string? LastAccountBaseUrl { get; set; }
    }

    public class CredentialManager {
        private readonly string _filePath;

        public CredentialManager() {
            string folder = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "Aconcagua"
            );

            Directory.CreateDirectory(folder);

            _filePath = Path.Combine(folder, "accounts.json");
        }

        private AccountStore LoadStore() {
            if (!File.Exists(_filePath))
                return new AccountStore();

            try {
                string json = File.ReadAllText(_filePath);

                return JsonSerializer.Deserialize<AccountStore>(json)
                       ?? new AccountStore();
            } catch {
                return new AccountStore();
            }
        }

        private void SaveStore(AccountStore store) {
            string json = JsonSerializer.Serialize(
                store,
                new JsonSerializerOptions {
                    WriteIndented = true
                });

            File.WriteAllText(_filePath, json);
        }

        private static string Protect(string password) {
            byte[] data = Encoding.UTF8.GetBytes(password);

            byte[] protectedData = ProtectedData.Protect(
                data,
                null,
                DataProtectionScope.CurrentUser
            );

            return Convert.ToBase64String(protectedData);
        }

        private static string Unprotect(string protectedPassword) {
            byte[] data = Convert.FromBase64String(protectedPassword);

            byte[] decrypted = ProtectedData.Unprotect(
                data,
                null,
                DataProtectionScope.CurrentUser
            );

            return Encoding.UTF8.GetString(decrypted);
        }

        public List<SavedAccount> LoadAccounts() {
            return LoadStore().Accounts;
        }

        public SavedAccount? GetLastAccount() {
            var store = LoadStore();

            if (store.LastAccountEmail == null ||
                store.LastAccountBaseUrl == null)
                return null;

            return store.Accounts.FirstOrDefault(a =>
                a.Email.Equals(store.LastAccountEmail, StringComparison.OrdinalIgnoreCase) &&
                a.BaseUrl.Equals(store.LastAccountBaseUrl, StringComparison.OrdinalIgnoreCase));
        }

        public SavedAccount? GetAccount(string email, string baseUrl) {
            return LoadStore().Accounts.FirstOrDefault(a =>
                a.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                a.BaseUrl.Equals(baseUrl, StringComparison.OrdinalIgnoreCase));
        }

        public string GetPassword(SavedAccount account) {
            return Unprotect(account.ProtectedPassword);
        }

        public void SaveAccount(
            string email,
            string password,
            string baseUrl) {
            var store = LoadStore();

            var account = store.Accounts.FirstOrDefault(a =>
                a.Email.Equals(email, StringComparison.OrdinalIgnoreCase) &&
                a.BaseUrl.Equals(baseUrl, StringComparison.OrdinalIgnoreCase));

            if (account == null) {
                account = new SavedAccount {
                    Email = email,
                    BaseUrl = baseUrl
                };

                store.Accounts.Add(account);
            }

            account.ProtectedPassword = Protect(password);

            store.LastAccountEmail = email;
            store.LastAccountBaseUrl = baseUrl;

            SaveStore(store);
        }

        public void SetLastAccount(SavedAccount account) {
            var store = LoadStore();

            store.LastAccountEmail = account.Email;
            store.LastAccountBaseUrl = account.BaseUrl;

            SaveStore(store);
        }

        public void RemoveAccount(SavedAccount account) {
            var store = LoadStore();

            store.Accounts.RemoveAll(a =>
                a.Email.Equals(account.Email, StringComparison.OrdinalIgnoreCase) &&
                a.BaseUrl.Equals(account.BaseUrl, StringComparison.OrdinalIgnoreCase));

            if (store.LastAccountEmail == account.Email &&
                store.LastAccountBaseUrl == account.BaseUrl) {
                store.LastAccountEmail = null;
                store.LastAccountBaseUrl = null;
            }

            SaveStore(store);
        }
    }

    public class CredentialManagerOld {
        private readonly string _filePath;

        public CredentialManagerOld() {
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