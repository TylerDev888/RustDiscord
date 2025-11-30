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
    [Verb("global", HelpText = VerbDescriptions.Global)]
    public class Global
    {
        [Option("BanId", HelpText = "Bans the specified Gamertag/PSN ID from the current server indefinitely.")]
        public string? BanId { get; set; }

        [Option("BanList", HelpText = "Prints a list of all banned players to the console.")]
        public bool BanList { get; set; }

        [Option("BanListEx", HelpText = "Prints a list of all banned players to the console, with ban notes.")]
        public bool BanListEx { get; set; }

        [Option("Bans", HelpText = "Prints a list of all banned players to the console.")]
        public bool Bans { get; set; }

        [Option("BroadcastAdminCommands", HelpText = "Toggles the display of debug commands to the in-game chat.")]
        public string? BroadcastAdminCommands { get; set; }

        [Option("DayView", HelpText = "Toggles eternal daylight for the player who entered it, regardless of server time.")]
        public string? DayView { get; set; }

        [Option("GetAuthLevel", HelpText = "Prints the current Auth Level for the specified player.")]
        public string? GetAuthLevel { get; set; }

        [Option("God", HelpText = "Toggles god mode for the player who entered it.")]
        public string? God { get; set; }

        [Option("Injure", HelpText = "Forces the target player into a downed state.")]
        public string? Injure { get; set; }

        [Option("KickAll", HelpText = "Kicks all players from the server.")]
        public bool KickAll { get; set; }

        [Option("KillAllPlayer", HelpText = "Kills all players in the server.")]
        public bool KillAllPlayer { get; set; }

        [Option("ModeratorId", HelpText = "Grants the target player Moderator (Tier 2) Auth Level.")]
        public string? ModeratorId { get; set; }

        [Option("NoGreen", HelpText = "Toggles the ability for Mods+ to hide their Auth Level status on the server.")]
        public string? NoGreen { get; set; }

        [Option("RemoveModerator", HelpText = "Revokes Moderator (Tier 2) Auth Level from the target player.")]
        public string? RemoveModerator { get; set; }

        [Option("RemoveVIP", HelpText = "Revokes VIP (Tier 1) Auth Level from the target player.")]
        public string? RemoveVIP { get; set; }

        [Option("Say", HelpText = "Displays the given message into the server chat.")]
        public string? Say { get; set; }

        [Option("SetVanishOther", HelpText = "Toggles Vanish for a target player on the server.")]
        public string? SetVanishOther { get; set; }

        [Option("SkipQueue", HelpText = "Allows the target player to skip the queue when the server is full.")]
        public string? SkipQueue { get; set; }

        [Option("Sleep", HelpText = "Forces the player who entered the command to go to sleep.")]
        public bool Sleep { get; set; }

        [Option("Teleport", HelpText = "Teleports the chosen player to a chosen location.")]
        public string? Teleport { get; set; }

        [Option("Teleport2Me", HelpText = "Teleports the chosen player to you.")]
        public string? Teleport2Me { get; set; }

        [Option("TeleportGrid", HelpText = "Teleports everyone in the server to a specified position.")]
        public string? TeleportGrid { get; set; }

        [Option("TeleportPos", HelpText = "Teleports a chosen player to a specified position.")]
        public string? TeleportPos { get; set; }

        [Option("Unban", HelpText = "Un-bans the specified player from the current server.")]
        public string? Unban { get; set; }

        [Option("VIPId", HelpText = "Grants the target player VIP (Tier 1) Auth Level.")]
        public string? VIPId { get; set; }

        public static async Task<int> Run(Global options, RustDiscordConnection client, GPortalBrowser browser)
        {
            string globalCommand = options.GetAuthLevel ?? options.BroadcastAdminCommands ?? options.DayView ?? options.God ?? options.Injure ?? options.Say ?? options.SetVanishOther ?? options.SkipQueue ?? options.Teleport ?? options.Teleport2Me ?? options.TeleportGrid ?? options.TeleportPos;

            if (!string.IsNullOrEmpty(options.BanId))
            {
                await client.SendMessage("Bans the specified Gamertag/PSN ID from the current server indefinitely.");
                browser.SendConsoleMessage($"global.banid {globalCommand}");
            }

            if (options.BanList)
            {
                await client.SendMessage("Prints a list of all banned players to the console.");
                browser.SendConsoleMessage("global.banlist");
            }

            if (options.BanListEx)
            {
                await client.SendMessage("Prints a list of all banned players to the console, with ban notes.");
                browser.SendConsoleMessage("global.banlistex");
            }

            if (options.Bans)
            {
                await client.SendMessage("Prints a list of all banned players to the console.");
                browser.SendConsoleMessage("global.bans");
            }

            if (!string.IsNullOrEmpty(options.BroadcastAdminCommands))
            {
                await client.SendMessage("Toggles the display of debug commands (like noclip/god/giveto) to the in-game chat.");
                browser.SendConsoleMessage($"global.broadcastadmincommands \"{options.BroadcastAdminCommands}\"");
            }

            if (!string.IsNullOrEmpty(options.DayView))
            {
                await client.SendMessage("Toggles eternal daylight for the player who entered it, regardless of server time.");
                browser.SendConsoleMessage($"global.dayview \"{options.DayView}\"");
            }

            if (!string.IsNullOrEmpty(options.GetAuthLevel))
            {
                await client.SendMessage("Prints the current Auth Level for the specified player.");
                browser.SendConsoleMessage($"global.getauthlevel {globalCommand}");
            }

            if (options.God != null)
            {
                await client.SendMessage("Toggles god mode for the player who entered it.");
                browser.SendConsoleMessage($"global.god \"{options.God}\"");
            }

            if (!string.IsNullOrEmpty(options.Injure))
            {
                await client.SendMessage("Forces the target player into a downed state.");
                browser.SendConsoleMessage($"global.injure \"{options.Injure}\"");
            }

            if (options.KickAll)
            {
                await client.SendMessage("Kicks all players from the server.");
                browser.SendConsoleMessage("global.kickall");
            }

            if (options.KillAllPlayer)
            {
                await client.SendMessage("Kills all players in the server.");
                browser.SendConsoleMessage("global.killallplayer");
            }

            if (!string.IsNullOrEmpty(options.ModeratorId))
            {
                await client.SendMessage("Grants the target player Moderator (Tier 2) Auth Level.");
                browser.SendConsoleMessage($"global.moderatorid {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.NoGreen))
            {
                await client.SendMessage("Toggles the ability for Mods+ to hide their Auth Level status on the server.");
                browser.SendConsoleMessage($"global.nogreen \"{options.NoGreen}\"");
            }

            if (!string.IsNullOrEmpty(options.RemoveModerator))
            {
                await client.SendMessage("Revokes Moderator (Tier 2) Auth Level from the target player.");
                browser.SendConsoleMessage($"global.removemoderator {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.RemoveVIP))
            {
                await client.SendMessage("Revokes VIP (Tier 1) Auth Level from the target player.");
                browser.SendConsoleMessage($"global.removevip {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.Say))
            {
                await client.SendMessage("Displays the given message into the server chat.");
                browser.SendConsoleMessage($"global.say \"{options.Say}\"");
            }

            if (!string.IsNullOrEmpty(options.SetVanishOther))
            {
                await client.SendMessage("Toggles Vanish for a target player on the server.");
                browser.SendConsoleMessage($"global.setvanishother {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.SkipQueue))
            {
                await client.SendMessage("Allows the target player to skip the queue when the server is full.");
                browser.SendConsoleMessage($"global.skipqueue {globalCommand}");
            }

            if (options.Sleep)
            {
                await client.SendMessage("Forces the player who entered the command to go to sleep.");
                browser.SendConsoleMessage("global.sleep");
            }

            if (!string.IsNullOrEmpty(options.Teleport))
            {
                await client.SendMessage("Teleports the chosen player to a chosen location.");
                browser.SendConsoleMessage($"global.teleport {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.Teleport2Me))
            {
                await client.SendMessage("Teleports the chosen player to you.");
                browser.SendConsoleMessage($"global.teleport2me {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.TeleportGrid))
            {
                await client.SendMessage("Teleports everyone in the server to a specified position.");
                browser.SendConsoleMessage($"global.teleportgrid {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.TeleportPos))
            {
                await client.SendMessage("Teleports a chosen player to a specified position.");
                browser.SendConsoleMessage($"global.teleportpos {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.Unban))
            {
                await client.SendMessage("Un-bans the specified player from the current server.");
                browser.SendConsoleMessage($"global.unban {globalCommand}");
            }

            if (!string.IsNullOrEmpty(options.VIPId))
            {
                await client.SendMessage("Grants the target player VIP (Tier 1) Auth Level.");
                browser.SendConsoleMessage($"global.vipid {globalCommand}");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
