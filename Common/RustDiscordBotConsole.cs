using CommandLine;
using CommandLine.Text;
using Common.Verbs;
using Discord.WebSocket;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Common
{
    public class RustDiscordBotConsole
    {
        private RustDiscordConnection _client;
        private GPortalBrowser _browser;

        public RustDiscordBotConsole(GPortalBrowser browser, RustDiscordConnection client)
        {
            _browser = browser;
            _client = client;
            _client.BotMessageReceived += ParseConsoleAsync;
        }

        private async Task ParseConsoleAsync(SocketMessage arg)
        {
            var args = arg.Content.Split(" ");

            var parser = new Parser(settings =>
            {
                settings.CaseSensitive = false;
                settings.HelpWriter = null;
            });

            var parserResult = parser.ParseArguments(args, LoadVerbs());

            await parserResult
                .WithParsedAsync(VerbMatchAsync);

            await parserResult
                .WithNotParsedAsync(errs => DisplayHelpAsync(parserResult, errs));
        }
        private async Task VerbMatchAsync(object obj)
        {
            switch (obj)
            {
                case AI a:
                    await AI.Run(a, _client, _browser);
                    break;
                case Antihack a:
                    await Antihack.Run(a, _client, _browser);
                    break;
                case BanItem b:
                    await BanItem.Run(b, _client, _browser);
                    break;
                case BradleyAPC b:
                    await BradleyAPC.Run(b, _client, _browser);
                    break;
                case CargoShip c:
                    await CargoShip.Run(c, _client, _browser);
                    break;
                case CCTV c:
                    await CCTV.Run(c, _client, _browser);
                    break;
                case Chat c:
                    await Chat.Run(c, _client, _browser);
                    break;
                case Chinook c:
                    await Chinook.Run(c, _client, _browser);
                    break;
                case Construction c:
                    await Construction.Run(c, _client, _browser);
                    break;
                case Crafting c:
                    await Crafting.Run(c, _client, _browser);
                    break;
                case DebugSettings d:
                    await DebugSettings.Run(d, _client, _browser);
                    break;
                case Entities e:
                    await Entities.Run(e, _client, _browser);
                    break;
                case RustEnvironment e:
                    await RustEnvironment.Run(e, _client, _browser);
                    break;
                case Events e:
                    await Events.Run(e, _client, _browser);
                    break;
                case Gambling g:
                    await Gambling.Run(g, _client, _browser);
                    break;
                case Global g:
                    await Global.Run(g, _client, _browser);
                    break;
                case Growables g:
                    await Growables.Run(g, _client, _browser);
                    break;
                case Helicopter h:
                    await Helicopter.Run(h, _client, _browser);
                    break;
                case Horses h:
                    await Horses.Run(h, _client, _browser);
                    break;
                case Inventory i:
                    await Inventory.Run(i, _client, _browser);
                    break;
                case Jobs j:
                    await Jobs.Run(j, _client, _browser);
                    break;
                case KillZone k:
                    await KillZone.Run(k, _client, _browser);
                    break;
                case Kits k:
                    await Kits.Run(k, _client, _browser);
                    break;
                case Modifiers m:
                    await Modifiers.Run(m, _client, _browser);
                    break;
                case Options o:
                    await Options.Run(o, _client, _browser);
                    break;
                case Recyclers r:
                    await Recyclers.Run(r, _client, _browser);
                    break;
                case RustServer s:
                    await RustServer.Run(s, _client, _browser);
                    break;
                case Weapons w:
                    await Weapons.Run(w, _client, _browser);
                    break;
                case Whitelist w:
                    await Whitelist.Run(w, _client, _browser);
                    break;
                default:
                    // Handle other cases or throw an exception for unknown types
                    throw new ArgumentException($"Unsupported type: {obj.GetType().Name}");
            }
        }
        private async Task DisplayHelpAsync<T>(ParserResult<T> result, IEnumerable<Error> errs)
        {
            var helpText = HelpText.AutoBuild(result, h =>
            {
                h.AdditionalNewLineAfterOption = false;
                h.Heading = "Rust Admin Discord Bot";
                h.Copyright = "Copyright (c) 2023 [FATE]";


                return HelpText.DefaultParsingErrorsHandler(result, h);
            }, e => e, verbsIndex: true);
            var text = helpText.ToString();

            if (!string.IsNullOrEmpty(text))
            {
                await _client.SendMessage(text);
            }
        }
        private Type[] LoadVerbs()
        {
            return Assembly.GetExecutingAssembly().GetTypes()
                .Where(t => t.GetCustomAttribute<VerbAttribute>() != null).ToArray();
        }
    }
    public class Line
    {
        public DateTime? TimeStamp { get; set; }
        public string Text { get; set; }
    }
}
