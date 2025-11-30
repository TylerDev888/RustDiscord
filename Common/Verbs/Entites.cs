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
    [Verb("entity", HelpText = VerbDescriptions.Entity)]
    public class Entities
    {

        [Option("DeleteBy", HelpText = "Destroys all buildings created by the target ID.")]
        public string DeleteBy { get; set; }

        [Option("DeleteEntity", HelpText = "Destroys the chosen entity and checks if it has an owner.")]
        public string DeleteEntity { get; set; }

        [Option("FindEntity", HelpText = "Prints a list of all items/animals/objects, etc. and their IDs & locations to the console log.")]
        public string FindEntity { get; set; }

        [Option("FindGroup", HelpText = "Prints a list of all objects in a specified group and their IDs & locations to the console log.")]
        public string FindGroup { get; set; }

        [Option("FindID", HelpText = "Finds an object based on its ID. You can find the ID from using find_entity.")]
        public string FindID { get; set; }

        [Option("FindParent", HelpText = "Finds an object’s parent, based on its ID.")]
        public string FindParent { get; set; }

        [Option("FindSelf", HelpText = "Finds information about the player who entered this command.")]
        public string FindSelf { get; set; }

        [Option("SpawnEntity", HelpText = "Spawns an object at the specified map co-ordinates.")]
        public string SpawnEntity { get; set; }

        [Option("SpawnItem", HelpText = "Spawns a dropped item at the specified map co-ordinates.")]
        public string SpawnItem { get; set; }


        public static async Task<int> Run(Entities entities, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(entities.DeleteBy))
            {
                await client.SendMessage($"Destroys all buildings created by the target ID: {entities.DeleteBy}.");
                browser.SendConsoleMessage($"entity.deleteby \"{entities.DeleteBy}\"");
            }

            else if (!string.IsNullOrEmpty(entities.DeleteEntity))
            {
                await client.SendMessage($"Destroys the chosen entity and checks if it has an owner: {entities.DeleteEntity}.");
                browser.SendConsoleMessage($"entity.deleteentity \"{entities.DeleteEntity}\"");
            }

            else if (!string.IsNullOrEmpty(entities.FindEntity))
            {
                await client.SendMessage($"Printing a list of all items/animals/objects, etc. and their IDs & locations to the console log: {entities.FindEntity}.");
                browser.SendConsoleMessage($"entity.find_entity \"{entities.FindEntity}\"");
            }

            else if (!string.IsNullOrEmpty(entities.FindGroup))
            {
                await client.SendMessage($"Printing a list of all objects in a specified group and their IDs & locations to the console log: {entities.FindGroup}.");
                browser.SendConsoleMessage($"entity.find_group \"{entities.FindGroup}\"");
            }

            else if (!string.IsNullOrEmpty(entities.FindID))
            {
                await client.SendMessage($"Finding an object based on its ID. You can find the ID from using find_entity: {entities.FindID}.");
                browser.SendConsoleMessage($"entity.find_id \"{entities.FindID}\"");
            }

            else if (!string.IsNullOrEmpty(entities.FindParent))
            {
                await client.SendMessage($"Finding an object’s parent, based on its ID: {entities.FindParent}.");
                browser.SendConsoleMessage($"entity.find_parent \"{entities.FindParent}\"");
            }

            else if (!string.IsNullOrEmpty(entities.FindSelf))
            {
                await client.SendMessage($"Finding information about the player who entered this command.");
                browser.SendConsoleMessage($"entity.find_self");
            }

            else if (!string.IsNullOrEmpty(entities.SpawnEntity))
            {
                var spawnEntityParams = entities.SpawnEntity.Split(' ');
                if (spawnEntityParams.Length == 2)
                {
                    await client.SendMessage($"Spawning an object at the specified map co-ordinates: {entities.SpawnEntity}.");
                    browser.SendConsoleMessage($"entity.spawn \"{spawnEntityParams[0]}\" \"{spawnEntityParams[1]}\"");
                }
                else
                {
                    await client.SendMessage($"Invalid parameters for spawn entity command: {entities.SpawnEntity}");
                }
            }

            else if (!string.IsNullOrEmpty(entities.SpawnItem))
            {
                var spawnItemParams = entities.SpawnItem.Split(' ');
                if (spawnItemParams.Length == 2)
                {
                    await client.SendMessage($"Spawning a dropped item at the specified map co-ordinates: {entities.SpawnItem}.");
                    browser.SendConsoleMessage($"entity.spawnitem \"{spawnItemParams[0]}\" \"{spawnItemParams[1]}\"");
                }
                else
                {
                    await client.SendMessage($"Invalid parameters for spawn item command: {entities.SpawnItem}");
                }
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
