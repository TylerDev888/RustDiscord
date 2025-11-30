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
    [Verb("inventory", HelpText = VerbDescriptions.Inventory)]
    public class Inventory
    {
        [Option("AddDefaultItem", HelpText = "Adds an item to the set of default items that players spawn with.")]
        public string? AddDefaultItem { get; set; }

        [Option("UnlockBlueprint", HelpText = "Unlocks a blueprint in the Tech Tree.")]
        public string? UnlockBlueprint { get; set; }

        [Option("ClearAll", HelpText = "Completely empties your inventory.")]
        public string? ClearAll { get; set; }

        [Option("ClearDefaultItems", HelpText = "Clears any items that have been added to the default inventory with adddefaultitem, meaning that players will no longer spawn with those items.")]
        public string? ClearDefaultItems { get; set; }

        [Option("ClearItemFromPlayers", HelpText = "Removes an item from everyone’s inventories.")]
        public string? ClearItemFromPlayers { get; set; }

        [Option("Give", HelpText = "Gives yourself an item. You can also add a quantity.")]
        public string? Give { get; set; }

        [Option("GiveAll", HelpText = "Gives everyone an item. You can also add a quantity.")]
        public string? GiveAll { get; set; }

        [Option("GiveDrop", HelpText = "Drops an item in front of you, instead of adding it to your inventory.")]
        public string? GiveDrop { get; set; }

        [Option("GiveTo", HelpText = "Gives a target player an item.")]
        public string? GiveTo { get; set; }

        [Option("RemoveDefaultItem", HelpText = "Removes an item from the set of default items the players spawn with.")]
        public string? RemoveDefaultItem { get; set; }

        [Option("RemoveFromCorpses", HelpText = "Removes an item from all corpses.")]
        public string? RemoveFromCorpses { get; set; }

        [Option("ResetBlueprintProgress", HelpText = "Resets everyone’s blueprint progress.")]
        public string? ResetBlueprintProgress { get; set; }

        [Option("UnlockAllBlueprints", HelpText = "Unlocks all blueprints for the player who entered the command.")]
        public string? UnlockAllBlueprints { get; set; }
        [Value(0, MetaName = "extraArgs", HelpText = "Extra arguments for processing.")]
        public IEnumerable<string> ExtraArguments { get; set; }

        public static async Task<int> Run(Inventory inventory, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(inventory.AddDefaultItem))
            {
                await client.SendMessage($"Adds an item to the set of default items that players spawn with: {inventory.AddDefaultItem}.");
                browser.SendConsoleMessage($"inventory.adddefaultitem \"{inventory.AddDefaultItem}\"");
            }

            if (!string.IsNullOrEmpty(inventory.UnlockBlueprint))
            {
                await client.SendMessage($"Unlocks a blueprint in the Tech Tree: {inventory.UnlockBlueprint}.");
                browser.SendConsoleMessage($"inventory.bpunlock \"{inventory.UnlockBlueprint}\"");
            }

            if (!string.IsNullOrEmpty(inventory.ClearAll))
            {
                await client.SendMessage($"Completely empties your inventory.");
                browser.SendConsoleMessage($"inventory.clearall");
            }

            if (!string.IsNullOrEmpty(inventory.ClearDefaultItems))
            {
                await client.SendMessage($"Clears any items that have been added to the default inventory with adddefaultitem, meaning that players will no longer spawn with those items.");
                browser.SendConsoleMessage($"inventory.cleardefaultitem");
            }

            if (!string.IsNullOrEmpty(inventory.ClearItemFromPlayers))
            {
                await client.SendMessage($"Removes an item from everyone’s inventories.");
                browser.SendConsoleMessage($"inventory.clearitemfromplayers \"{inventory.ClearItemFromPlayers}\"");
            }

            if (!string.IsNullOrEmpty(inventory.Give))
            {
                await client.SendMessage($"Gives yourself an item. You can also add a quantity: {inventory.Give}.");
                browser.SendConsoleMessage($"inventory.give \"{inventory.Give}\"");
            }

            if (!string.IsNullOrEmpty(inventory.GiveAll))
            {
                await client.SendMessage($"Gives everyone an item. You can also add a quantity: {inventory.GiveAll}.");
                browser.SendConsoleMessage($"inventory.giveall \"{inventory.GiveAll}\"");
            }

            if (!string.IsNullOrEmpty(inventory.GiveDrop))
            {
                await client.SendMessage($"Drops an item in front of you, instead of adding it to your inventory: {inventory.GiveDrop}.");
                browser.SendConsoleMessage($"inventory.givedrop \"{inventory.GiveDrop}\"");
            }

            if (!string.IsNullOrEmpty(inventory.GiveTo))
            {
                await client.SendMessage($"Gives a target player an item: {inventory.GiveTo}.");
                browser.SendConsoleMessage($"inventory.giveto \"{inventory.GiveTo}\"");
            }

            if (!string.IsNullOrEmpty(inventory.RemoveDefaultItem))
            {
                await client.SendMessage($"Removes an item from the set of default items the players spawn with: {inventory.RemoveDefaultItem}.");
                browser.SendConsoleMessage($"inventory.removedefaultitem \"{inventory.RemoveDefaultItem}\"");
            }

            if (!string.IsNullOrEmpty(inventory.RemoveFromCorpses))
            {
                await client.SendMessage($"Removes an item from all corpses: {inventory.RemoveFromCorpses}.");
                browser.SendConsoleMessage($"inventory.removefromcorpses \"{inventory.RemoveFromCorpses}\"");
            }

            if (!string.IsNullOrEmpty(inventory.ResetBlueprintProgress))
            {
                await client.SendMessage($"Resets everyone’s blueprint progress.");
                browser.SendConsoleMessage($"inventory.resetbp");
            }

            if (!string.IsNullOrEmpty(inventory.UnlockAllBlueprints))
            {
                await client.SendMessage($"Unlocks all blueprints for the player who entered the command.");
                browser.SendConsoleMessage($"inventory.unlockall");
            }

            return 0;
        }
    }
}
