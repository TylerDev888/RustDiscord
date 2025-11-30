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
    [Verb("modifiers", HelpText = VerbDescriptions.Modifiers)]
    public class Modifiers
    {
        [Option("ListAllModifiers", HelpText = "All the items which have modifiers, and the modifiers themselves are printed to the server console.")]
        public string ListAllModifiers { get; set; }
        [Option("ListModifiers", HelpText = "When the server next restarts, such as on save, the list of possible modifiers for the item with the inputted itemshortname will appear in the console.")]
        public string ListModifiers { get; set; }

        [Option("ClearAllModifiers", HelpText = "Removes all modifiers from all items.")]
        public string ClearAllModifiers { get; set; }

        [Option("ClearModifier", HelpText = "Removes a previously applied modifier from an item. You can also use 'all' to remove all of the modifiers on that item.")]
        public string ClearModifier { get; set; }

        [Option("SetCollectionRate", HelpText = "Sets the relative collection rate of 'pickup-ables' like nodettes and harvestables like hemp.")]
        public string SetCollectionRate { get; set; }

        [Option("SetGatherRate", HelpText = "Sets the relative collection rate of 'gatherables' like trees and ore-nodes.")]
        public string SetGatherRate { get; set; }

        [Option("SetToolRate", HelpText = "Sets the relative 'gather rate' of a tool, like Rock, Axes, and Hatchets etc.")]
        public string SetToolRate { get; set; }

        [Option("SetLootSpawn", HelpText = "Sets the relative amount of 'loot' that spawns, in crates, barrels, etc.")]
        public string SetLootSpawn { get; set; }

        [Option("SetCookingSpeed", HelpText = "Sets the relative 'cooking speed' of a furnace-able items.")]
        public string SetCookingSpeed { get; set; }

        [Option("SetCookingYield", HelpText = "Sets the relative 'cooking yield' of a furnace-able item.")]
        public string SetCookingYield { get; set; }

        [Option("SetFuelUse", HelpText = "Controls the relative amount of Low Grade Fuel that furnaces use. Max 3x")]
        public string SetFuelUse { get; set; }

        [Option("SetCookingSpeedMultiplier", HelpText = "Controls the relative speed of Furnace cooking. Max 3x")]
        public string SetCookingSpeedMultiplier { get; set; }

        public static async Task<int> Run(Modifiers modifiers, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(modifiers.ListAllModifiers))
            {
                await client.SendMessage("All items with modifiers will be printed to the console on save or restart of the server.");
                browser.SendConsoleMessage("modifiers.listallmodifiers");
            }

            if (!string.IsNullOrEmpty(modifiers.ListModifiers))
            {
                await client.SendMessage("When the server next restarts, such as on save, the list of possible modifiers for the item with the inputted itemshortname will appear in the console.");
                browser.SendConsoleMessage($"modifiers.listmodifiers \"{modifiers.ListModifiers}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.ClearAllModifiers))
            {
                await client.SendMessage("Removes all modifiers from all items.");
                browser.SendConsoleMessage("modifiers.clearallmodifiers");
            }

            if (!string.IsNullOrEmpty(modifiers.ClearModifier))
            {
                await client.SendMessage("Removes a previously applied modifier from an item. You can also use 'all' to remove all of the modifiers on that item.");
                browser.SendConsoleMessage($"modifiers.clearmodifier \"{modifiers.ClearModifier}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetCollectionRate))
            {
                await client.SendMessage("Sets the relative collection rate of 'pickup-ables' like nodettes and harvestables like hemp.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetCollectionRate}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetGatherRate))
            {
                await client.SendMessage("Sets the relative collection rate of 'gatherables' like trees and ore-nodes.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetGatherRate}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetToolRate))
            {
                await client.SendMessage("Sets the relative 'gather rate' of a tool, like Rock, Axes, and Hatchets etc.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetToolRate}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetLootSpawn))
            {
                await client.SendMessage("Sets the relative amount of 'loot' that spawns, in crates, barrels, etc.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetLootSpawn}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetCookingSpeed))
            {
                await client.SendMessage("Sets the relative 'cooking speed' of a furnace-able items.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetCookingSpeed}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetCookingYield))
            {
                await client.SendMessage("Sets the relative 'cooking yield' of a furnace-able item.");
                browser.SendConsoleMessage($"modifiers.setmodifier \"{modifiers.SetCookingYield}\"");
            }

            if (!string.IsNullOrEmpty(modifiers.SetFuelUse))
            {
                await client.SendMessage("Controls the relative amount of Low Grade Fuel that furnaces use. Max 3x");
                browser.SendConsoleMessage($"craft.furnaceusagemultiplier {modifiers.SetFuelUse}");
            }

            if (!string.IsNullOrEmpty(modifiers.SetCookingSpeedMultiplier))
            {
                await client.SendMessage("Controls the relative speed of Furnace cooking. Max 3x");
                browser.SendConsoleMessage($"craft.itemcookspeedmultiplier {modifiers.SetCookingSpeedMultiplier}");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
