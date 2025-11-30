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
    [Verb("jobs", HelpText = VerbDescriptions.Jobs)]
    public class Jobs
    {
        [Option("GetDiveSiteCounts", HelpText = "Prints a count of all dive sites in the console log.")]
        public string GetDiveSiteCounts { get; set; }

        [Option("KillAllDiveSites", HelpText = "Destroys all divesites on the map.")]
        public string KillAllDiveSites { get; set; }

        [Option("GetJunkPileCounts", HelpText = "Prints a count of all junksites in the console log.")]
        public string GetJunkPileCounts { get; set; }

        public static async Task<int> Run(Jobs opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.GetDiveSiteCounts))
            {
                await client.SendMessage("Prints a count of all dive sites in the console log.");
                browser.SendConsoleMessage($"divesite.getdivesitecounts \"{opts.GetDiveSiteCounts}\"");
            }

            if (!string.IsNullOrEmpty(opts.KillAllDiveSites))
            {
                await client.SendMessage("Destroys all divesites on the map.");
                browser.SendConsoleMessage($"divesite.killalldivesites \"{opts.KillAllDiveSites}\"");
            }

            if (!string.IsNullOrEmpty(opts.GetJunkPileCounts))
            {
                await client.SendMessage("Prints a count of all junksites in the console log.");
                browser.SendConsoleMessage($"junkpile.getjunkpilecounts \"{opts.GetJunkPileCounts}\"");
            }

            return 0;
        }
    }
}
