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
    [Verb("cctv", HelpText = VerbDescriptions.Cctv)]
    public class CCTV
    {
        [Option("AssignmentCooldown", HelpText = "When a player is in the frame of a CCTV camera, this integer defines how often the camera screen updates. Lower is faster.")]
        public string? AssignmentCooldown { get; set; }

        [Option("EnableCctv", HelpText = "Toggles CCTV cameras’ rendering abilities.")]
        public string? EnableCctv { get; set; }

        public static async Task<int> Run(CCTV opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.AssignmentCooldown))
            {
                await client.SendMessage("When a player is in the frame of a CCTV camera, this integer defines how often the camera screen updates. Lower is faster.");
                browser.SendConsoleMessage($"cctvrender.assignmentcooldown \"{opts.AssignmentCooldown}\"");
            }

            if (!string.IsNullOrEmpty(opts.EnableCctv))
            {
                await client.SendMessage("Toggles CCTV cameras’ rendering abilities.");
                browser.SendConsoleMessage($"cctvrender.enabled \"{opts.EnableCctv}\"");
            }

            return 0;
        }
    }
}
