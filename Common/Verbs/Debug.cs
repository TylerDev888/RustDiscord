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
    [Verb("debug", HelpText = VerbDescriptions.Debug)]
    public class DebugSettings
    {
        [Option("breakheld", HelpText = "Breaks the current item in your hands.")]
        public string? BreakHeld { get; set; }

        [Option("debugcamera", HelpText = "Activates a free camera with various controls.")]
        public string? DebugCamera { get; set; }

        [Option("disablecondition", HelpText = "Toggles degradation of tools and weapons based on usage.")]
        public string? DisableCondition { get; set; }

        [Option("noclip", HelpText = "Toggles NoClip mode, allowing players to fly and pass through objects.")]
        public string? NoClip { get; set; }

        [Option("puzzlereset", HelpText = "Resets all keycard puzzles in monuments, including loot.")]
        public string? PuzzleReset { get; set; }

        public static async Task<int> Run(DebugSettings options, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(options.BreakHeld))
            {
                await client.SendMessage("Breaks the current item in your hands.");
                browser.SendConsoleMessage("debug.breakheld");
            }

            if (!string.IsNullOrEmpty(options.DebugCamera))
            {
                await client.SendMessage("Activates a free camera with various controls.");
                browser.SendConsoleMessage("debug.debugcamera");
            }

            if (!string.IsNullOrEmpty(options.DisableCondition))
            {
                await client.SendMessage("Toggles degradation of tools and weapons based on usage.");
                browser.SendConsoleMessage($"debug.disablecondition \"{options.DisableCondition}\"");
            }

            if (!string.IsNullOrEmpty(options.NoClip))
            {
                await client.SendMessage("Toggles NoClip mode, allowing players to fly and pass through objects.");
                browser.SendConsoleMessage($"debug.noclip \"{options.NoClip}\"");
            }

            if (!string.IsNullOrEmpty(options.PuzzleReset))
            {
                await client.SendMessage("Resets all keycard puzzles in monuments, including loot.");
                browser.SendConsoleMessage("debug.puzzlereset");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }
            return 0;
        }
    }
}
