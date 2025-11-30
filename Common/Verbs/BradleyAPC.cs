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
    [Verb("bradley", HelpText = VerbDescriptions.Bradley)]
    public class BradleyAPC
    {
        [Option("Enable", HelpText = "Toggles the Bradley APC spawning function.")]
        public string Enable { get; set; }

        [Option("QuickRespawn", HelpText = "Toggles the Bradley Quick-Respawn function.")]
        public string QuickRespawn { get; set; }

        [Option("RespawnDelay", HelpText = "Controls the amount of time after the Bradley APC is destroyed, that it respawns. Time is measured in real-world minutes.")]
        public string RespawnDelay { get; set; }

        [Option("RespawnDelayVariance", HelpText = "Defines the variance at which the Bradley APC spawns. Smaller is less variance.")]
        public string RespawnDelayVariance { get; set; }

        public static async Task<int> Run(BradleyAPC opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.Enable))
            {
                await client.SendMessage("Toggles the Bradley APC spawning function.");
                browser.SendConsoleMessage($"bradley.enabled \"{opts.Enable}\"");
            }

            if (!string.IsNullOrEmpty(opts.QuickRespawn))
            {
                await client.SendMessage("Toggles the Bradley Quick-Respawn function.");
                browser.SendConsoleMessage($"bradley.quickrespawn \"{opts.QuickRespawn}\"");
            }

            if (!string.IsNullOrEmpty(opts.RespawnDelay))
            {
                await client.SendMessage("Controls the amount of time after the Bradley APC is destroyed, that it respawns. Time is measured in real-world minutes.");
                browser.SendConsoleMessage($"bradley.respawndelayminutes \"{opts.RespawnDelay}\"");
            }

            if (!string.IsNullOrEmpty(opts.RespawnDelayVariance))
            {
                await client.SendMessage("Defines the variance at which the Bradley APC spawns. Smaller is less variance.");
                browser.SendConsoleMessage($"bradley.respawndelayvariance \"{opts.RespawnDelayVariance}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
