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
    [Verb("killzone", HelpText = VerbDescriptions.Killzone)]
    public class KillZone
    {
        [Option("setmonumentkillzone", HelpText = "Toggle PvP Zones around the entered monument.")]
        public string SetMonumentKillZone { get; set; }

        [Option("clearMonumentKillzones", HelpText = "Clears all active PvP Zones on the map. Sets every monument killzone to 0.")]
        public string ClearMonumentKillzones { get; set; }

        [Option("listMonumentKillzones", HelpText = "Lists all active PvP Zones in the console.")]
        public string ListMonumentKillzones { get; set; }

        public static async Task<int> Run(KillZone options, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(options.SetMonumentKillZone))
            {
                await client.SendMessage("Toggle PvP Zones around the entered monument.");
                browser.SendConsoleMessage($"setmonumentkillzone {options.SetMonumentKillZone}");
            }

            if (!string.IsNullOrEmpty(options.ClearMonumentKillzones))
            {
                await client.SendMessage("Clears all active PvP Zones on the map. Sets every monument killzone to 0.");
                browser.SendConsoleMessage("clearMonumentKillzones");
            }

            if (!string.IsNullOrEmpty(options.ListMonumentKillzones))
            {
                await client.SendMessage("Lists all active PvP Zones in the console.");
                browser.SendConsoleMessage("listMonumentKillzones");
            }

            return 0;
        }
    }
}
