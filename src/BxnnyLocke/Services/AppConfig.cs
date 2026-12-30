using System.Reflection;
using System.Text.Json;
using MySql.Data.MySqlClient;

namespace BxnnyLocke
{
    /// <summary>
    /// Deployment settings (database, update server). Read from <c>appsettings.json</c>, which is
    /// embedded into the executable at build time if present and is never committed (see
    /// <c>appsettings.example.json</c>). A file next to the executable overrides the embedded one.
    /// </summary>
    public sealed class AppConfig
    {
        public string DbServer { get; set; } = "";
        public int DbPort { get; set; } = 3306;
        public string DbName { get; set; } = "";
        public string DbUser { get; set; } = "";
        public string DbPassword { get; set; } = "";
        /// <summary>URL of the remote version.json used by the auto-updater. Empty disables updates.</summary>
        public string UpdateUrl { get; set; } = "";

        public static AppConfig Current { get; } = Load();

        public MySqlConnectionStringBuilder ConnectionString() => new MySqlConnectionStringBuilder
        {
            Server = DbServer,
            Port = (uint)DbPort,
            Database = DbName,
            UserID = DbUser,
            Password = DbPassword,
            SslMode = MySqlSslMode.Disabled,
            AllowPublicKeyRetrieval = true
        };

        private static AppConfig Load()
        {
            try
            {
                string file = Path.Combine(AppContext.BaseDirectory, "appsettings.json");
                if (File.Exists(file))
                    return Parse(File.ReadAllText(file));

                using Stream? embedded = Assembly.GetExecutingAssembly()
                    .GetManifestResourceStream("BxnnyLocke.appsettings.json");
                if (embedded != null)
                    return Parse(new StreamReader(embedded).ReadToEnd());
            }
            catch (Exception ex)
            {
                Logger.LogException("Could not read appsettings.json", ex);
            }
            return new AppConfig();
        }

        private static AppConfig Parse(string json) =>
            JsonSerializer.Deserialize<AppConfig>(json) ?? new AppConfig();
    }
}
