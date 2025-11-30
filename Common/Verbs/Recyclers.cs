using CommandLine.Text;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Verbs
{
    [Verb("Recycler", HelpText = VerbDescriptions.Recycler)]
    public class Recyclers
    {
        [Option("Dome", HelpText = "Enables the spawning of recyclers at the Dome.")]
        public string EnableDome { get; set; }

        [Option("FishingVillageLarge", HelpText = "Enables the spawning of recyclers at the Large Fishing Village.")]
        public string EnableFishingVillageLarge { get; set; }

        [Option("FishingVillageSmall", HelpText = "Enables the spawning of recyclers at the Small Fishing Villages.")]
        public string EnableFishingVillageSmall { get; set; }

        [Option("LargeOilRig", HelpText = "Enables the spawning of recyclers at the Large Oil Rig.")]
        public string EnableLargeOilRig { get; set; }

        [Option("SmallOilRig", HelpText = "Enables the spawning of recyclers at the Small Oil Rig.")]
        public string EnableSmallOilRig { get; set; }

        [Option("Stables", HelpText = "Enables the spawning of recyclers at the Stables (Large Barn) and Ranch.")]
        public string EnableStables { get; set; }

        [Option("CargoShip", HelpText = "Enables the spawning of recyclers on the Cargo Ship (both variants).")]
        public string EnableCargoShip { get; set; }

        [Option("DisableAtMonument", HelpText = "Disables the recycler spawn at the given monument (listed above).")]
        public string DisableAtMonument { get; set; }

        [Option("GetConfigs", HelpText = "Returns a list of available configs.")]
        public string GetConfigs { get; set; }

        [Option("GetEnabledConfigs", HelpText = "Returns a list of currently enabled configs.")]
        public string GetEnabledConfigs { get; set; }

        public static async Task<int> Run(Recyclers recycler, Common.RustDiscordConnection client, Common.GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(recycler.EnableDome))
            {
                await client.SendMessage("Spawning a recycler at Dome. A wipe is required to see these changes.");

                browser.SendConsoleMessage($"monumentspawns.enableconfig \"dome_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableDome))
            {
                await client.SendMessage("Enabling the spawning of recyclers at Dome. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"dome_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableFishingVillageLarge))
            {
                await client.SendMessage("Enabling the spawning of recyclers at the Large Fishing Village. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"fishing_village_large_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableFishingVillageSmall))
            {
                await client.SendMessage("Enabling the spawning of recyclers at the Small Fishing Villages. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"fishing_village_small_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableLargeOilRig))
            {
                await client.SendMessage("Enabling the spawning of recyclers at the Large Oil Rig. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"oilrig_large_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableSmallOilRig))
            {
                await client.SendMessage("Enabling the spawning of recyclers at the Small Oil Rig. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"oilrig_small_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableStables))
            {
                await client.SendMessage("Enabling the spawning of recyclers at the Stables (Large Barn) and Ranch. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"stables_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.EnableCargoShip))
            {
                await client.SendMessage("Enabling the spawning of recyclers on the Cargo Ship (both variants). A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.enableconfig \"cargoship_recycler\"");
            }

            if (!string.IsNullOrEmpty(recycler.DisableAtMonument))
            {
                await client.SendMessage($"Disabling the recycler spawn at {recycler.DisableAtMonument}. A wipe is required to see these changes.");
                browser.SendConsoleMessage($"monumentspawns.disableconfig \"{recycler.DisableAtMonument}\"");
            }

            if (!string.IsNullOrEmpty(recycler.GetConfigs))
            {
                await client.SendMessage("Returning a list of available configs.");
                browser.SendConsoleMessage($"monumentspawns.getconfigs");
            }

            if (!string.IsNullOrEmpty(recycler.GetEnabledConfigs))
            {
                await client.SendMessage("Returning a list of currently enabled configs.");
                browser.SendConsoleMessage($"monumentspawns.getenabledconfigs");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
