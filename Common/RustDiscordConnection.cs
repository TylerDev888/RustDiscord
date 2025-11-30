using Discord;
using Discord.Rest;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class RustDiscordConnection
    {
        private DiscordSocketClient _client { get; }
        private SocketGuild? _server { get; set; }
        private SocketTextChannel? _channel { get; set; }
        private RustDiscordConnectionConfig _config { get; }
        public Func<Task>? BotReady { get; set; }
        public Func<SocketMessage, Task>? BotMessageReceived { get; set; }

        public RustDiscordConnection(RustDiscordConnectionConfig config)
        {
            var clientOptions = new DiscordSocketConfig()
            {
                GatewayIntents = GatewayIntents.AllUnprivileged | GatewayIntents.MessageContent,
                LogGatewayIntentWarnings = true
            };
            _client = new DiscordSocketClient(clientOptions);
            _client.Log += Log;
            _client.Ready += Ready;
            _client.MessageReceived += MessageReceived;
            _config = config;
        }
        public async Task LoginAysnc()
        {
            await _client.LoginAsync(TokenType.Bot, _config.AuthKey);
            await _client.StartAsync();
        }
        public void JoinServer(string serverKey)
        {
            var id = _config.Servers.Single(s => s.Name == serverKey).Id;

            _server = _client.GetGuild(id);
        }
        public void JoinChannel(string channelKey)
        {
            var id = _config.Channels.Single(s => s.Name == channelKey).Id;

            if (_server != null)
            {
                _channel = _server.GetTextChannel(id);
            }
        }
        public async Task SendMessage(string message)
        {
            if (_channel != null)
            {
                var pageSize = 1991;
                for (int i = 0; i < message.Length; i += pageSize)
                {
                    int length = Math.Min(pageSize, message.Length - i);
                    string page = message.Substring(i, length);
                    await _channel.SendMessageAsync(DiscordMsgFormatting(page));
                }
            }
        }
        private string DiscordMsgFormatting(string msg) => "``` " + msg + "```";

        private static Task Log(LogMessage arg)
        {
            Console.WriteLine(arg);
            return Task.CompletedTask;
        }
        private async Task Ready()
        {
            Console.WriteLine($"Bot is connected as {_client.CurrentUser}");

            if (BotReady != null)
            {
                await BotReady();
            }
        }
        private async Task MessageReceived(SocketMessage arg)
        {
            if (arg.Author?.Id != _client.CurrentUser?.Id && arg.Channel.Id == _channel?.Id)
            {
                Console.WriteLine($"Message received: {arg.Content}");

                if (BotMessageReceived != null)
                {
                    await BotMessageReceived(arg);
                }
            }
        }
    }
    public class Server
    {
        public UInt64 Id { get; set; }
        public string? Name { get; set; }
    }
    public class Channel
    {
        public UInt64 Id { get; set; }
        public string? Name { get; set; }
    }
}
