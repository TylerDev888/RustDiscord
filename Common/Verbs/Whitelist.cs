using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Verbs
{
    using System;
    using System.Threading.Tasks;
    using CommandLine;
    using Common;

    [Verb("whitelist", HelpText = VerbDescriptions.Whitelist)]
    public class Whitelist
    {
        [Option("AddPlayer", HelpText = "Adds the given Player ID (In-game name) to the Whitelist. Has no function if Whitelist is Disabled.")]
        public string? AddPlayer { get; set; }

        [Option("RemovePlayer", HelpText = "Removes the given Player ID (In-game name) from the Whitelist.")]
        public string? RemovePlayer { get; set; }

        public static async Task<int> Run(Whitelist options, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(options.AddPlayer))
            {
                await client.SendMessage("Adds the given Player ID (In-game name) to the Whitelist. Has no function if Whitelist is Disabled.");
                browser.SendConsoleMessage($"global.whitelistid \"{options.AddPlayer}\"");
            }

            if (!string.IsNullOrEmpty(options.RemovePlayer))
            {
                await client.SendMessage("Removes the given Player ID (In-game name) from the Whitelist.");
                browser.SendConsoleMessage($"global.removewhitelist \"{options.RemovePlayer}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
