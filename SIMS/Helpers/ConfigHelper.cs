using System;
using System.IO;
using System.Text.Json;

namespace SIMS.Helpers
{
    public static class ConfigHelper
    {
        private static JsonDocument? _config;
        private static readonly string _configFileName = "appsettings.json";

        public static void LoadConfiguration()
        {
            try
            {
                // Try to find appsettings.json in current directory or parent directories
                string? configPath = FindConfigFile();
                
                if (string.IsNullOrEmpty(configPath))
                {
                    System.Diagnostics.Debug.WriteLine($"WARNING: Configuration file not found. Searched for: {_configFileName}");
                    return; // Configuration will be optional for now
                }

                string json = File.ReadAllText(configPath);
                _config = JsonDocument.Parse(json);
                System.Diagnostics.Debug.WriteLine($"Configuration loaded from: {configPath}");
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Failed to load configuration: {ex.Message}");
                // Don't throw - allow app to run with optional payment features
            }
        }

        private static string? FindConfigFile()
        {
            // Try multiple search paths
            string[] searchPaths = new[]
            {
                // Current working directory
                Path.Combine(Directory.GetCurrentDirectory(), _configFileName),
                
                // Application base directory
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, _configFileName),
                
                // Project root (for development)
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", _configFileName),
                
                // Build output sibling
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "..", "..", "..", "..", _configFileName)
            };

            foreach (var path in searchPaths)
            {
                string fullPath = Path.GetFullPath(path);
                if (File.Exists(fullPath))
                {
                    return fullPath;
                }
            }

            return null;
        }

        public static string GetStripePublicKey()
        {
            EnsureConfigLoaded();
            try
            {
                var publicKey = _config?.RootElement.GetProperty("Stripe").GetProperty("PublicKey").GetString();
                if (string.IsNullOrEmpty(publicKey) || publicKey.Contains("YOUR_PUBLIC_KEY"))
                    return ""; // Return empty instead of throwing - allows testing without keys
                return publicKey;
            }
            catch
            {
                return ""; // Return empty on error
            }
        }

        public static string GetStripeSecretKey()
        {
            EnsureConfigLoaded();
            try
            {
                var secretKey = _config?.RootElement.GetProperty("Stripe").GetProperty("SecretKey").GetString();
                if (string.IsNullOrEmpty(secretKey) || secretKey.Contains("YOUR_SECRET_KEY"))
                    return ""; // Return empty instead of throwing
                return secretKey;
            }
            catch
            {
                return ""; // Return empty on error
            }
        }

        public static bool IsStripeConfigured()
        {
            string publicKey = GetStripePublicKey();
            string secretKey = GetStripeSecretKey();
            return !string.IsNullOrEmpty(publicKey) && !string.IsNullOrEmpty(secretKey);
        }

        private static void EnsureConfigLoaded()
        {
            if (_config == null)
            {
                LoadConfiguration();
            }
        }
    }
}
