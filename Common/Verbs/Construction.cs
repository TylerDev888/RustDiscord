using CommandLine.Text;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Common;
using System.Diagnostics.Contracts;

namespace Common.Verbs
{
    [Verb("construction", HelpText = VerbDescriptions.Construction)]
    public class Construction
    {
        [Option("DemolishableTimeSeconds", HelpText = "Controls the amount of time after a building block is built that it can be demolished for free. Time is measured in real-world seconds.")]
        public string DemolishableTimeSeconds { get; set; }

        [Option("DemolishHammer", HelpText = "Toggles the Demolish ability for the Hammer, allowing it to immediately destroy any building block you own.")]
        public string DemolishHammer { get; set; }

        [Option("FreeConstruction", HelpText = "Toggles the ability to build structures without consuming resources. A Building Plan is still required by the player.")]
        public string FreeConstruction { get; set; }

        [Option("FreeUpgrading", HelpText = "Toggles the ability to upgrade building blocks without consuming resources.")]
        public string FreeUpgrading { get; set; }

        [Option("GetBuildingInfo", HelpText = "Prints the building information for the structure you’re looking at to the console log.")]
        public string GetBuildingInfo { get; set; }

        [Option("GetVendingMachineInfo", HelpText = "Prints the building information for the vending machine you’re looking at to the console log.")]
        public string GetVendingMachineInfo { get; set; }

        [Option("NukeBuilding", HelpText = "Obliterates the target building. Takes a Building ID, found by running the getbuildinginfo command.")]
        public string NukeBuilding { get; set; }

        public static async Task<int> Run(Construction construct, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(construct.DemolishableTimeSeconds))
            {
                await client.SendMessage($"Controls the amount of time after a building block is built that it can be demolished for free: {construct.DemolishableTimeSeconds} seconds.");
                browser.SendConsoleMessage($"construct.demolishabletimeseconds \"{construct.DemolishableTimeSeconds}\"");
            }

            if (!string.IsNullOrEmpty(construct.DemolishHammer))
            {
                await client.SendMessage($"Toggles the Demolish ability for the Hammer, allowing it to immediately destroy any building block you own: {construct.DemolishHammer}.");
                browser.SendConsoleMessage($"construct.demolishhammer \"{construct.DemolishHammer}\"");
            }

            if (!string.IsNullOrEmpty(construct.FreeConstruction))
            {
                await client.SendMessage($"Toggles the ability to build structures without consuming resources. A Building Plan is still required by the player: {construct.FreeConstruction}.");
                browser.SendConsoleMessage($"construct.freeconstruction \"{construct.FreeConstruction}\"");
            }

            if (!string.IsNullOrEmpty(construct.FreeUpgrading))
            {
                await client.SendMessage($"Toggles the ability to upgrade building blocks without consuming resources: {construct.FreeUpgrading}.");
                browser.SendConsoleMessage($"construct.freeupgrading \"{construct.FreeUpgrading}\"");
            }

            if (!string.IsNullOrEmpty(construct.GetBuildingInfo))
            {
                await client.SendMessage($"Prints the building information for the structure you’re looking at to the console log.");
                browser.SendConsoleMessage($"construct.getbuildinginfo");
            }

            if (!string.IsNullOrEmpty(construct.GetVendingMachineInfo))
            {
                await client.SendMessage($"Prints the building information for the vending machine you’re looking at to the console log.");
                browser.SendConsoleMessage($"construct.getvendingmachineinfo");
            }

            if (!string.IsNullOrEmpty(construct.NukeBuilding))
            {
                await client.SendMessage($"Obliterates the target building. Takes a Building ID, found by running the getbuildinginfo command: {construct.NukeBuilding}.");
                browser.SendConsoleMessage($"construct.nukebuilding \"{construct.NukeBuilding}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
