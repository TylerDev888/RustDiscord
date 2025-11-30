using CommandLine.Text;
using CommandLine;
using Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Verbs
{
    [Verb("helicopter", HelpText = VerbDescriptions.Helicopter)]
    public class Helicopter
    {
        [Option("Call", HelpText = "Summons the Attack Helicopter to roam the map if the event is active.")]
        public string Call { get; set; }

        [Option("CallToMe", HelpText = "Calls the Attack Helicopter to patrol the area around the player who entered the command.")]
        public string CallToMe { get; set; }

        [Option("Drop", HelpText = "Spawn an Attack Helicopter at a specified player’s location.")]
        public string Drop { get; set; }

        [Option("DropAtPlayer", HelpText = "Spawn an Attack Helicopter at a specified player’s location.")]
        public string DropAtPlayer { get; set; }

        public static async Task<int> Run(Helicopter opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.Call))
            {
                await client.SendMessage("Summons the Attack Helicopter to roam the map if the event is active.");
                browser.SendConsoleMessage("heli.call");
            }

            if (!string.IsNullOrEmpty(opts.CallToMe))
            {
                await client.SendMessage("Calls the Attack Helicopter to patrol the area around the player who entered the command.");
                browser.SendConsoleMessage("heli.calltome");
            }

            if (!string.IsNullOrEmpty(opts.Drop))
            {
                await client.SendMessage("Spawn an Attack Helicopter at a specified player’s location.");
                browser.SendConsoleMessage($"heli.drop \"{opts.Drop}\"");
            }

            if (!string.IsNullOrEmpty(opts.DropAtPlayer))
            {
                await client.SendMessage("Spawn an Attack Helicopter at a specified player’s location.");
                browser.SendConsoleMessage($"heli.dropatplayer \"{opts.DropAtPlayer}\"");
            }

            return 0;
        }
    }
}
