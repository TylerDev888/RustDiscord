using CommandLine.Text;
using CommandLine;
using Common;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Verbs
{
    [Verb("banitem", HelpText = VerbDescriptions.BanItem)]
    public class BanItem
    {
        [Value(0, MetaName = "itemshortname", Required = true, HelpText = "The short name of the item.")]
        public string? ItemShortName { get; set; }

        [Value(1, MetaName = "command", Required = true, HelpText = "The command to apply to the item.")]
        public string? Command { get; set; }

        public static async Task<int> Run(BanItem options, RustDiscordConnection client, GPortalBrowser browser)
        {
            string itemCommand = $"\"{options.ItemShortName}\" \"{options.Command}\"";

            switch (options.Command.ToLower())
            {
                case "all":
                    await client.SendMessage($"Completely removes {options.ItemShortName} from the server, making it unobtainable.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "uncraft":
                    await client.SendMessage($"Unbans {options.ItemShortName}, and it will return to normal.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "nocrafting":
                    await client.SendMessage($"Bans crafting of {options.ItemShortName}.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "techtreebypass":
                    await client.SendMessage($"Completely removes {options.ItemShortName} from the Tech Tree, but you can still research things below it.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "techtreeblockpath":
                    await client.SendMessage($"Completely removes {options.ItemShortName} from the Tech Tree, and you can no longer research things below it.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "notechtree":
                    await client.SendMessage($"Completely removes {options.ItemShortName} and all items below it from the Tech Tree.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "researchedtableblocked":
                    await client.SendMessage($"Removes the ability for {options.ItemShortName} to be researched from a Research Table.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "noresearch":
                    await client.SendMessage($"Removes the ability for {options.ItemShortName} to be researched from anywhere.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "noitemspawn":
                    await client.SendMessage($"Stops {options.ItemShortName} from spawning in any container and removes it from all inventories.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "noblueprintspawn":
                    await client.SendMessage($"Stops the blueprint of {options.ItemShortName} from spawning in crates, boxes, etc.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                case "nospawn":
                    await client.SendMessage($"Stops both {options.ItemShortName} and its blueprints from spawning at all.");
                    browser.SendConsoleMessage($"banitem {itemCommand}");
                    break;

                default:
                    await client.SendMessage($"Unknown command: {options.Command}");
                    break;
            }


            return 0;
        }
    }
}
