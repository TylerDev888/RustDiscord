using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class RustDiscordBot
    {
        private RustDiscordBotConsole _botConsole { get; set; }
        private RustDiscordBotLogViewer _logViewer { get; set; }    
        private GPortalBrowserConfig _browserConfig { get; set; } = new GPortalBrowserConfig();
        private RustDiscordConnectionConfig _connectionConfig { get; set; } = new RustDiscordConnectionConfig();

        private RustDiscordConnection _client;
        private GPortalBrowser _browser;

        private string _server = "RUSTS NEW [FATE]";
        private string _channel = "RUST SERVER CONSOLE";


        public RustDiscordBot() 
        {
            if (LoadConfiguration())
            {
                _browser = new GPortalBrowser(_browserConfig);
                _client = new RustDiscordConnection(_connectionConfig);
                _client.BotReady += ReadyAsync;
                _logViewer = new RustDiscordBotLogViewer(_browser, _client);
            }
        }
        public bool LoadConfiguration()
        {
#pragma warning disable CS8601 // Possible null reference assignment.
            _browserConfig = JsonConvert.DeserializeObject<GPortalBrowserConfig>(File.ReadAllText("GPortal.json"));
#pragma warning restore CS8601 // Possible null reference assignment.

#pragma warning disable CS8601 // Possible null reference assignment.
            _connectionConfig = JsonConvert.DeserializeObject<RustDiscordConnectionConfig>(File.ReadAllText("Discord.json"));
#pragma warning restore CS8601 // Possible null reference assignment.

            if (_browserConfig == null || _connectionConfig == null)
            {
                return false;
            }

            return true;
        }
        public void SaveConfiguration()
        {
            File.WriteAllText("GPortal.json", JsonConvert.SerializeObject(_browserConfig));
            File.WriteAllText("Discord.json", JsonConvert.SerializeObject(_connectionConfig));
        }
        public async Task StartAsync()
        {
            await _browser.LoginAysnc();

            _browser.NavigateToConsole();

            await _client.LoginAysnc();
        }
        private async Task ReadyAsync()
        {
            _client.JoinServer(_server);

            _client.JoinChannel(_channel);

            _botConsole = new RustDiscordBotConsole(_browser, _client);

            await _client.SendMessage("Rust Server Bot is now active. \n ------------------------------- \n --help' for usage.");

            await _logViewer.RunAsync();

            await Task.CompletedTask;
        }
    }
}
