using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Collections.Generic;

namespace CloudflareCachePurge
{
    public class CloudflareConfig
    {
        public string Domain { get; set; }
        public string ZoneId { get; set; }
        public string ApiToken { get; set; }

        public bool IsValid()
        {
            return !string.IsNullOrWhiteSpace(Domain) &&
                   !string.IsNullOrWhiteSpace(ZoneId) &&
                   !string.IsNullOrWhiteSpace(ApiToken);
        }
    }

    public static class ConfigManager
    {
        private static readonly string AppDataPath =
            Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
                "CloudflareCachePurge");

        private static readonly string ConfigFilePath =
            Path.Combine(AppDataPath, "config.dat");

        public static void SaveConfigs(List<CloudflareConfig> configs)
        {
            if (configs == null || configs.Count == 0)
            {
                DeleteConfig();
                return;
            }

            var validConfigs = configs.FindAll(c => c != null && c.IsValid());
            if (validConfigs.Count == 0)
            {
                DeleteConfig();
                return;
            }

            Directory.CreateDirectory(AppDataPath);

            string json = JsonSerializer.Serialize(validConfigs);
            byte[] secretBytes = Encoding.UTF8.GetBytes(json);
            byte[] encryptedBytes = ProtectedData.Protect(
                secretBytes,
                optionalEntropy: null,
                scope: DataProtectionScope.CurrentUser);

            File.WriteAllBytes(ConfigFilePath, encryptedBytes);
        }

        public static List<CloudflareConfig> LoadConfigs()
        {
            if (!File.Exists(ConfigFilePath))
                return new List<CloudflareConfig>();

            try
            {
                byte[] encryptedBytes = File.ReadAllBytes(ConfigFilePath);
                byte[] decryptedBytes = ProtectedData.Unprotect(
                    encryptedBytes,
                    optionalEntropy: null,
                    scope: DataProtectionScope.CurrentUser);

                string json = Encoding.UTF8.GetString(decryptedBytes);

                return JsonSerializer.Deserialize<List<CloudflareConfig>>(json)
                       ?? new List<CloudflareConfig>();
            }
            catch (CryptographicException)
            {
                return new List<CloudflareConfig>();
            }
            catch (JsonException)
            {
                return new List<CloudflareConfig>();
            }
            catch (IOException)
            {
                return new List<CloudflareConfig>();
            }
        }

        private static void DeleteConfig()
        {
            try
            {
                if (File.Exists(ConfigFilePath))
                    File.Delete(ConfigFilePath);
            }
            catch (IOException)
            {
                // Best effort cleanup.
            }
        }
    }
}
