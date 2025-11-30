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
    [Verb("server", HelpText = VerbDescriptions.Server)]
    public class RustServer
    {
        [Option("Commands", HelpText = "Displays the link to the offical D11 Rust Console server administration wiki")]
        public string? Commands { get; set; }
        [Option("Restart", HelpText = "This will reset the server.")]
        public string? Restart { get; set; }
        [Option("Stop", HelpText = "This will stop the server fully.")]
        public string? Stop { get; set; }
        [Option("Start", HelpText = "This will start the server up.")]
        public string? Start { get; set; }
        [Option("Broadcast", HelpText = "Send a message to everyone playing on the server.")]
        public string? Broadcast { get; set; }
        [Option("Discord", HelpText = "Send a discord advertisement to everyone playing on the server.")]
        public string? Discord { get; set; }
        [Option("Logging", HelpText = "Toggle the server log being sent to the discord chat.")]
        public string? LogsToggle { get; set; }
        [Option("combatlogclient", HelpText = "Prints the combat log of a player to the console.")]
        public string? CombatLogClient { get; set; }

        [Option("d11oobcheck", HelpText = "Toggles the out-of-bounds killbox underneath the map.")]
        public string? D11OOBCheck { get; set; }

        [Option("globalchat", HelpText = "Toggles global chat. Global chat messages are seen by all players in the server.")]
        public string? GlobalChat { get; set; }

        [Option("god", HelpText = "Toggles god mode (invincibility) for the player who entered the command.")]
        public string? GodMode { get; set; }

        [Option("numsleepingplayers", HelpText = "Displays the current number of sleeping players on the server.")]
        public string? NumSleepingPlayers { get; set; }

        [Option("lognoterenames", HelpText = "Toggles logging of when Notes are renamed.")]
        public string? NoteLogRenames { get; set; }

        [Option("boatcorpsesec", HelpText = "Defines how long destroyed boats persist (in seconds) before being despawned.")]
        public string? BoatCorpseSeconds { get; set; }

        [Option("maxteamsize", HelpText = "Defines the maximum amount of players that a team can have.")]
        public string? MaxTeamSize { get; set; }

        [Option("sleeptoggleother", HelpText = "Sends the target player to a sleeping state.")]
        public string? SleepToggleOther { get; set; }

        public static async Task<int> Run(RustServer server, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrWhiteSpace(server.Commands))
            {
                await client.SendMessage("https://rust-console-edition.gitbook.io/rust-console-edition-community-servers");
            }
            else if (!string.IsNullOrWhiteSpace(server.Restart))
            {
                browser.RestartServer();
            }
            else if (!string.IsNullOrEmpty(server.Broadcast))
            {
                await client.SendMessage("Broadcasting message to the server.");
                browser.SendConsoleMessage($"global.say {server.Broadcast}");
            }
            else if (!string.IsNullOrEmpty(server.Discord))
            {
                await client.SendMessage("Broadcasting message to the server.");
                browser.SendConsoleMessage($"global.say Rusts new [FATE]");
                browser.SendConsoleMessage($"global.say Join the discord https://discord.gg/DNZRDhEA3z");
            }
            else if (!string.IsNullOrEmpty(server.CombatLogClient))
            {
                await client.SendMessage("Viewing combat log for player with ID: " + server.CombatLogClient);

                browser.SendConsoleMessage($"server.combatlogclient {server.CombatLogClient}");
            }
            else if (!string.IsNullOrEmpty(server.D11OOBCheck))
            {
                await client.SendMessage("Toggling out-of-bounds check: " + server.D11OOBCheck);

                browser.SendConsoleMessage($"server.d11oobcheck {server.D11OOBCheck}");
            }

            else if (!string.IsNullOrEmpty(server.GlobalChat))
            {
                await client.SendMessage("Toggling global chat: " + server.GlobalChat);

                browser.SendConsoleMessage($"server.globalchat {server.GlobalChat}");
            }

            else if (!string.IsNullOrEmpty(server.GodMode))
            {
                await client.SendMessage("Toggling god mode: " + server.GodMode);

                browser.SendConsoleMessage($"server.god {server.GodMode}");
            }

            else if (!string.IsNullOrEmpty(server.NumSleepingPlayers))
            {
                await client.SendMessage("Displaying the number of sleeping players.");

                browser.SendConsoleMessage($"servermgr.numsleepingplayers");
            }

            else if (!string.IsNullOrEmpty(server.NoteLogRenames))
            {
                await client.SendMessage("Toggling logging of Note renames: " + server.NoteLogRenames);

                browser.SendConsoleMessage($"note.lognoterenames {server.NoteLogRenames}");
            }

            else if (!string.IsNullOrEmpty(server.BoatCorpseSeconds))
            {
                await client.SendMessage("Defining boat corpse duration: " + server.BoatCorpseSeconds + " seconds");

                browser.SendConsoleMessage($"vehicle.boat_corpse_seconds {server.BoatCorpseSeconds}");
            }

            else if (!string.IsNullOrEmpty(server.MaxTeamSize))
            {
                await client.SendMessage("Defining max team size: " + server.MaxTeamSize);

                browser.SendConsoleMessage($"relationshipmanager.maxteamsize {server.MaxTeamSize}");
            }

            else if (!string.IsNullOrEmpty(server.SleepToggleOther))
            {
                await client.SendMessage("Putting player with ID " + server.SleepToggleOther + " to sleep.");

                browser.SendConsoleMessage($"relationshipmanager.sleeptoggleother {server.SleepToggleOther}");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }
            return 0;
        }
    }
}
