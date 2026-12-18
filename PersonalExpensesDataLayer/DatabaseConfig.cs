using System;
using System.IO;
using System.Text.Json;
using MySqlConnector;

namespace PersonalExpensesDataLayer
{
    public class DatabaseSettings
    {
        public string Server { get; set; } = "localhost";
        public uint Port { get; set; } = 3306;
        public string Database { get; set; } = "personal_expenses_db";
        public string UserId { get; set; } = "root";
        public string Password { get; set; } = string.Empty;
    }

    public static class DatabaseConfig
    {
        private static readonly string SettingsFilePath =
            Path.Combine(AppContext.BaseDirectory, "dbsettings.json");

        public static DatabaseSettings LoadSettings()
        {
            if (File.Exists(SettingsFilePath))
            {
                try
                {
                    string json = File.ReadAllText(SettingsFilePath);
                    var parsed = JsonSerializer.Deserialize<DatabaseSettings>(json, new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });
                    if (parsed != null)
                    {
                        return parsed;
                    }
                }
                catch
                {
                    // Fall back to default XAMPP settings if dbsettings.json cannot be parsed.
                }
            }

            return new DatabaseSettings();
        }

        public static void SaveSettings(DatabaseSettings settings)
        {
            string json = JsonSerializer.Serialize(settings, new JsonSerializerOptions { WriteIndented = true });
            File.WriteAllText(SettingsFilePath, json);
        }

        public static string BuildServerConnectionString(DatabaseSettings settings)
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = settings.Server,
                Port = settings.Port,
                UserID = settings.UserId,
                Password = settings.Password,
                ConnectionTimeout = 5
            };
            return builder.ConnectionString;
        }

        public static string BuildDatabaseConnectionString(DatabaseSettings settings)
        {
            var builder = new MySqlConnectionStringBuilder
            {
                Server = settings.Server,
                Port = settings.Port,
                Database = settings.Database,
                UserID = settings.UserId,
                Password = settings.Password,
                ConnectionTimeout = 5
            };
            return builder.ConnectionString;
        }
    }
}

