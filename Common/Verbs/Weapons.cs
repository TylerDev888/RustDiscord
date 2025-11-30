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
    [Verb("weapons", HelpText = VerbDescriptions.Weapons)]
    public class Weapons
    {
        [Option("FullStartingMagazine", HelpText = "Toggles a full ammunition magazine when you get a weapon. The default starting ammunition is <50%.")]
        public string FullStartingMagazine { get; set; }

        [Option("InfiniteAmmo", HelpText = "Toggles infinite ammunition, meaning that the ammunition count in your magazine does not go down.")]
        public string InfiniteAmmo { get; set; }

        public static async Task<int> Run(Weapons opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.FullStartingMagazine))
            {
                await client.SendMessage("Toggles a full ammunition magazine when you get a weapon. The default starting ammunition is <50%.");
                browser.SendConsoleMessage($"baseprojectile.fullstartingmagazine \"{opts.FullStartingMagazine}\"");
            }

            if (!string.IsNullOrEmpty(opts.InfiniteAmmo))
            {
                await client.SendMessage("Toggles infinite ammunition, meaning that the ammunition count in your magazine does not go down.");
                browser.SendConsoleMessage($"baseprojectile.infiniteammo \"{opts.InfiniteAmmo}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
