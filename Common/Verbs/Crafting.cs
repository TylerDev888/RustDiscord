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
    [Verb("Crafting", HelpText = VerbDescriptions.Crafting)]
    public class Crafting
    {
        [Option("BaseCraftSpeed", HelpText = "Affects the default crafting speed. Higher is faster, default is 1.")]
        public string? BaseCraftSpeed { get; set; }

        [Option("ClearDefaultBlueprints", HelpText = "Clears the list of default blueprints, resetting to Rock & Torch.")]
        public string? ClearDefaultBlueprints { get; set; }

        [Option("FreeCrafting", HelpText = "Makes all crafting cost no resources.")]
        public string? FreeCrafting { get; set; }

        [Option("InstantCrafting", HelpText = "Makes all crafting instant.")]
        public string? InstantCrafting { get; set; }

        [Option("FreeUpgrading", HelpText = "Toggles the ability to upgrade building blocks without consuming resources.")]
        public string? FreeUpgradingCraft { get; set; }

        [Option("AddDefaultBlueprint", HelpText = "Adds the 'item blueprint' to the player’s inventory upon spawning.")]
        public string? AddDefaultBlueprint { get; set; }

        [Option("RemoveDefaultBlueprint", HelpText = "Removes the 'item blueprint' from the list of default items on spawn.")]
        public string? RemoveDefaultBlueprint { get; set; }

        [Option("GetBuildingInfo", HelpText = "Prints the building information for the structure you’re looking at to the console log.")]
        public string? GetBuildingInfoCraft { get; set; }

        [Option("GetVendingMachineInfo", HelpText = "Prints the building information for the vending machine you’re looking at to the console log.")]
        public string? GetVendingMachineInfoCraft { get; set; }

        [Option("NukeBuilding", HelpText = "Obliterates the target building. Takes a Building ID, found by running the getbuildinginfo command.")]
        public string? NukeBuildingCraft { get; set; }

        public static async Task<int> Run(Crafting craft, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(craft.BaseCraftSpeed))
            {
                await client.SendMessage($"Affects the default crafting speed. Higher is faster, default is 1: {craft.BaseCraftSpeed}.");
                browser.SendConsoleMessage($"craft.basecraftspeed \"{craft.BaseCraftSpeed}\"");
            }

            if (!string.IsNullOrEmpty(craft.ClearDefaultBlueprints))
            {
                await client.SendMessage("Clears the list of default blueprints, resetting to Rock & Torch.");
                browser.SendConsoleMessage("craft.cleardefaultblueprint");
            }

            if (!string.IsNullOrEmpty(craft.FreeCrafting))
            {
                await client.SendMessage("Makes all crafting cost no resources.");
                browser.SendConsoleMessage($"craft.freecrafting \"{craft.FreeCrafting}\"");
            }

            if (!string.IsNullOrEmpty(craft.InstantCrafting))
            {
                await client.SendMessage("Makes all crafting instant.");
                browser.SendConsoleMessage($"craft.instantcrafting \"{craft.InstantCrafting}\"");
            }

            if (!string.IsNullOrEmpty(craft.FreeUpgradingCraft))
            {
                await client.SendMessage("Toggles the ability to upgrade building blocks without consuming resources.");
                browser.SendConsoleMessage($"construct.freeupgrading \"{craft.FreeUpgradingCraft}\"");
            }

            if (!string.IsNullOrEmpty(craft.AddDefaultBlueprint))
            {
                await client.SendMessage("Adds the 'item blueprint' to the player’s inventory upon spawning.");
                browser.SendConsoleMessage($"craft.adddefaultblueprint \"{craft.AddDefaultBlueprint}\"");
            }

            if (!string.IsNullOrEmpty(craft.RemoveDefaultBlueprint))
            {
                await client.SendMessage("Removes the 'item blueprint' from the list of default items on spawn.");
                browser.SendConsoleMessage($"craft.removedefaultblueprint \"{craft.RemoveDefaultBlueprint}\"");
            }

            if (!string.IsNullOrEmpty(craft.GetBuildingInfoCraft))
            {
                await client.SendMessage("Prints the building information for the structure you’re looking at to the console log.");
                browser.SendConsoleMessage($"construct.getbuildinginfo");
            }

            if (!string.IsNullOrEmpty(craft.GetVendingMachineInfoCraft))
            {
                await client.SendMessage("Prints the building information for the vending machine you’re looking at to the console log.");
                browser.SendConsoleMessage($"construct.getvendingmachineinfo");
            }

            if (!string.IsNullOrEmpty(craft.NukeBuildingCraft))
            {
                await client.SendMessage($"Obliterates the target building. Takes a Building ID, found by running the getbuildinginfo command: {craft.NukeBuildingCraft}.");
                browser.SendConsoleMessage($"construct.nukebuilding \"{craft.NukeBuildingCraft}\"");
            }
            return 0;
        }
    }
}
