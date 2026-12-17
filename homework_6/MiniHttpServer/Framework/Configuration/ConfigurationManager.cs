using System.Text.Json;

namespace MiniHttpServer.Framework.Configuration
{
    public sealed class ConfigurationManager
    {
        private static readonly Lazy<ConfigurationManager> _instance = new Lazy<ConfigurationManager>(() => new ConfigurationManager());

        public static ConfigurationManager Instance => _instance.Value;
        public ServerSettings? Settings { get; private set; }

        private ConfigurationManager()
        {
            Load();
        }

        private void Load()
        {
            if (!File.Exists("settings.json"))
            {
                Settings = null;
                return;
            }

            string json = File.ReadAllText("settings.json");
            Settings = JsonSerializer.Deserialize<ServerSettings>(json);
        }
        public void Reload()
        {
            Load();
        }
    }
}
