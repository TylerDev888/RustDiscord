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
    [Verb("env", HelpText = VerbDescriptions.Env)]
    public class RustEnvironment
    {
        [Option("AddTime", HelpText = "Adds a specified number of hours to the current time. (Int is a whole number)")]
        public string? AddTime { get; set; }

        [Option("ProgressTime", HelpText = "Enable this to stop time progression on the server (no day/night cycle).")]
        public string? ProgressTime { get; set; }

        [Option("SetTime", HelpText = "Sets the time to the specified hour (24 hour clock). Example: env.time 11")]
        public string? SetTime { get; set; }

        public static async Task<int> Run(RustEnvironment env, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(env.AddTime))
            {
                await client.SendMessage($"Adds {env.AddTime} hours to the current time.");
                browser.SendConsoleMessage($"env.addtime \"{env.AddTime}\"");
            }

            if (!string.IsNullOrEmpty(env.ProgressTime))
            {
                await client.SendMessage("Enables or disables time progression on the server.");
                browser.SendConsoleMessage($"env.progresstime \"{env.ProgressTime}\"");
            }

            if (!string.IsNullOrEmpty(env.SetTime))
            {
                await client.SendMessage($"Sets the time to {env.SetTime} (24 hour clock).");
                browser.SendConsoleMessage($"env.time {env.SetTime}");
            }

            return 0;
        }
    }
}
