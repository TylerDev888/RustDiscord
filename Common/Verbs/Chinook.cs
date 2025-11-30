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
    [Verb("chinook", HelpText = VerbDescriptions.Chinook)]
    public class Chinook
    {
        [Option("SetDropZone", HelpText = "Sets the next Chinook Code Locked Crate drop zone to be at the specified monument.")]
        public string? SetDropZone { get; set; }

        [Option("Call", HelpText = "Calls the cargo plane and will choose a random drop location.")]
        public string? Call { get; set; }

        [Option("Drop", HelpText = "Calls the cargo plane and will drop a supply crate at the player's position.")]
        public string? Drop { get; set; }

        public static async Task<int> Run(Chinook opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.SetDropZone))
            {
                await client.SendMessage("Sets the next Chinook Code Locked Crate drop zone to be at the specified monument.");
                browser.SendConsoleMessage($"dropcrate.heli_setdropzone \"{opts.SetDropZone}\"");
            }

            if (!string.IsNullOrEmpty(opts.Call))
            {
                await client.SendMessage("Calls the cargo plane and will choose a random drop location.");
                browser.SendConsoleMessage("supply.call");
            }

            if (!string.IsNullOrEmpty(opts.Drop))
            {
                await client.SendMessage("Calls the cargo plane and will drop a supply crate at the player's position.");
                browser.SendConsoleMessage("supply.drop");
            }

            return 0;
        }
    }
}
