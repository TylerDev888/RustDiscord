using CommandLine.Text;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;

namespace Common.Verbs
{
    [Verb("grow", HelpText = VerbDescriptions.Grow)]
    public class Growables
    {
        [Option("fast", HelpText = "Advances the growth stages of all growables in an area of 6km around the player who entered the command.")]
        public string? AdvancedGrowth { get; set; }
        [Option("kill", HelpText = "Sets the status of all growables in a radius around the player as dying.")]
        public string? Kill { get; set; }

        public static async Task<int> Run(Growables grow, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(grow.AdvancedGrowth))
            {
                await client.SendMessage("Fired AdvancedGrowth");
                browser.SendConsoleMessage("growableentity.growall");
            }

            else if (!string.IsNullOrEmpty(grow.Kill))
            {
                await client.SendMessage("Fired Kill");
                browser.SendConsoleMessage("growableentity.setalldying");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
