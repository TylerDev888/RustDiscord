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
    [Verb("kit", HelpText = VerbDescriptions.Kit)]
    public class Kits
    {
        [Option("List", HelpText = "Lists active kits on the server in the console.")]
        public string? ListKits { get; set; }

        [Option("Add", HelpText = "Adds an item to the kit, or creates a new kit if no kits with your chosen name exist.")]
        public string? AddKit { get; set; }

        [Option("Remove", HelpText = "Removes an item from the kit, deletes it if empty.")]
        public string? RemoveKit { get; set; }

        [Option("Delete", HelpText = "Deletes a kit, regardless of how many items are in it.")]
        public string? DeleteKit { get; set; }

        [Option("Rename", HelpText = "Changes the defined kit name to a new name.")]
        public string? RenameKit { get; set; }

        [Option("SpawnToGroup", HelpText = "Adds the defined kit to spawn for all users in the defined group.")]
        public string? SpawnKitToGroup { get; set; }

        [Option("RemoveFromGroup", HelpText = "Removes the defined kit and stops it from spawning for all users in the defined group.")]
        public string? RemoveKitFromGroup { get; set; }

        [Option("GiveToGroup", HelpText = "Gives a defined kit to a defined group once.")]
        public string? GiveKitToGroup { get; set; }

        [Option("GiveToPlayer", HelpText = "Gives a defined kit to a defined player once.")]
        public string? GiveKitToPlayer { get; set; }

        [Option("GiveToAll", HelpText = "Gives a defined kit to all players once.")]
        public string? GiveKitToAll { get; set; }

        [Option("GetInfo", HelpText = "Provides info about the given kit.")]
        public string? GetKitInfo { get; set; }

        public static async Task<int> Run(Kits kit, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(kit.ListKits))
            {
                await client.SendMessage("Listing active kits on the server in the console.");
                browser.SendConsoleMessage("kit list");
            }

            else if (!string.IsNullOrEmpty(kit.AddKit))
            {
                await client.SendMessage("Adding an item to the kit or creating a new kit if it doesn't exist.");
                browser.SendConsoleMessage($"kit add {kit.AddKit}");
            }

            else if (!string.IsNullOrEmpty(kit.RemoveKit))
            {
                await client.SendMessage("Removing an item from the kit, deletes it if empty.");
                browser.SendConsoleMessage($"kit remove {kit.RemoveKit}");
            }

            else if (!string.IsNullOrEmpty(kit.DeleteKit))
            {
                await client.SendMessage("Deleting a kit, regardless of how many items are in it.");
                browser.SendConsoleMessage($"kit delete {kit.DeleteKit}");
            }

            else if (!string.IsNullOrEmpty(kit.RenameKit))
            {
                var pieces = kit.RenameKit.Split(" ");
                kit.RenameKit = pieces[0];
                var newName = pieces[1];

                await client.SendMessage("Changing the defined kit name to a new name.");
                browser.SendConsoleMessage($"kit edit {kit.RenameKit} changename \"{newName}\"");
            }

            else if (!string.IsNullOrEmpty(kit.SpawnKitToGroup))
            {
                var pieces = kit.SpawnKitToGroup.Split(" ");
                kit.SpawnKitToGroup = pieces[0];
                var group = pieces[1];

                await client.SendMessage("Adding the defined kit to spawn for all users in the defined group.");
                browser.SendConsoleMessage($"kit edit {kit.SpawnKitToGroup} addgroup \"{group}\"");
            }

            else if (!string.IsNullOrEmpty(kit.RemoveKitFromGroup))
            {
                var pieces = kit.RemoveKitFromGroup.Split(" ");
                kit.RemoveKitFromGroup = pieces[0];
                var group = pieces[1];

                await client.SendMessage("Removing the defined kit and stopping it from spawning for all users in the defined group.");
                browser.SendConsoleMessage($"kit edit {kit.RemoveKitFromGroup} removegroup \"{group}\"");
            }

            else if (!string.IsNullOrEmpty(kit.GiveKitToGroup))
            {
                var pieces = kit.GiveKitToGroup.Split(" ");
                kit.GiveKitToGroup = pieces[0];
                var group = pieces[1];

                await client.SendMessage("Giving the defined kit to a defined group once.");
                browser.SendConsoleMessage($"kit givetogroup {kit.GiveKitToGroup} \"{group}\"");
            }

            else if (!string.IsNullOrEmpty(kit.GiveKitToPlayer))
            {
                var pieces = kit.GiveKitToPlayer.Split(" ");
                kit.GiveKitToPlayer = pieces[0];
                var playerId = pieces[1];

                await client.SendMessage("Giving the defined kit to a defined player once.");
                browser.SendConsoleMessage($"kit givetoplayer {kit.GiveKitToPlayer} \"{playerId}\"");
            }

            else if (!string.IsNullOrEmpty(kit.GiveKitToAll))
            {
                await client.SendMessage("Giving the defined kit to all players once.");
                browser.SendConsoleMessage($"kit givetoall {kit.GiveKitToAll}");
            }

            else if (!string.IsNullOrEmpty(kit.GetKitInfo))
            {
                await client.SendMessage($"Providing info about the given kit: {kit.GetKitInfo}.");
                browser.SendConsoleMessage($"kit info {kit.GetKitInfo}");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
