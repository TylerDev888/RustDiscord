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
    [Verb("ai", HelpText = VerbDescriptions.Ai)]
    public class AI
    {
        [Option("AddIgnorePlayer", HelpText = "Adds the target ID to the NPCs ignore-list, meaning that they won’t be targeted by hostile AI.")]
        public string? AddIgnorePlayer { get; set; }

        [Option("BrainStats", HelpText = "Prints the amount of 'brains' on the map. Each AI has 1 brain.")]
        public string? BrainStats { get; set; }

        [Option("ClearIgnoredPlayers", HelpText = "Clears the ignore-list, meaning everyone is targetable by the AI.")]
        public string? ClearIgnoredPlayers { get; set; }

        [Option("KillAnimals", HelpText = "Kills all animals on the server.")]
        public string? KillAnimals { get; set; }

        [Option("KillScientists", HelpText = "Kills all scientists on the server.")]
        public string? KillScientists { get; set; }

        [Option("PrintIgnoredPlayers", HelpText = "Prints the list of currently ignored players to the console.")]
        public string? PrintIgnoredPlayers { get; set; }

        [Option("RemoveIgnorePlayer", HelpText = "Removes the target ID from the NPCs ignore-list, meaning that they will be targeted by hostile AI.")]
        public string? RemoveIgnorePlayer { get; set; }

        [Option("PrintAIStats", HelpText = "Prints AI stats.")]
        public string? PrintAIStats { get; set; }

        public static async Task<int> Run(AI ai, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(ai.AddIgnorePlayer))
            {
                await client.SendMessage($"Adds the target ID to the NPCs ignore-list, meaning that they won’t be targeted by hostile AI: {ai.AddIgnorePlayer}.");
                browser.SendConsoleMessage($"ai.addignoreplayer \"{ai.AddIgnorePlayer}\"");
            }

            else if (!string.IsNullOrEmpty(ai.BrainStats))
            {
                await client.SendMessage("Printing the amount of 'brains' on the map. Each AI has 1 brain.");
                browser.SendConsoleMessage("ai.brainstats");
            }

            else if (!string.IsNullOrEmpty(ai.ClearIgnoredPlayers))
            {
                await client.SendMessage("Clears the ignore-list, meaning everyone is targetable by the AI.");
                browser.SendConsoleMessage("ai.clearignoredplayers");
            }

            else if (!string.IsNullOrEmpty(ai.KillAnimals))
            {
                await client.SendMessage("Kills all animals on the server.");
                browser.SendConsoleMessage("ai.killanimals");
            }

            else if (!string.IsNullOrEmpty(ai.KillScientists))
            {
                await client.SendMessage("Kills all scientists on the server.");
                browser.SendConsoleMessage("ai.killscientists");
            }

            else if (!string.IsNullOrEmpty(ai.PrintIgnoredPlayers))
            {
                await client.SendMessage("Printing the list of currently ignored players to the console.");
                browser.SendConsoleMessage("ai.printignoredplayers");
            }

            else if (!string.IsNullOrEmpty(ai.RemoveIgnorePlayer))
            {
                await client.SendMessage($"Removes the target ID from the NPCs ignore-list, meaning that they will be targeted by hostile AI: {ai.RemoveIgnorePlayer}.");
                browser.SendConsoleMessage($"ai.removeignoreplayer {ai.RemoveIgnorePlayer}");
            }

            else if (!string.IsNullOrEmpty(ai.PrintAIStats))
            {
                await client.SendMessage("Printing AI stats.");
                browser.SendConsoleMessage("attackentity.print_ai_stats");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
