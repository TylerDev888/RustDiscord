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
    [Verb("horse", HelpText = VerbDescriptions.Horse)]
    public class Horses
    {
        [Option("DecayMinutes", HelpText = "Defines the amount of minutes taken for a horse to die when unattended. (Int is a whole number)")]
        public string DecayMinutes { get; set; }

        [Option("DungTimeScale", HelpText = "Production rate of horse dung. Higher is faster")]
        public string DungTimeScale { get; set; }

        public static async Task<int> Run(Horses horse, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(horse.DecayMinutes))
            {
                await client.SendMessage($"Defines the amount of minutes taken for a horse to die when unattended: {horse.DecayMinutes}.");
                browser.SendConsoleMessage($"baseridableanimal.decayminutes \"{horse.DecayMinutes}\"");
            }

            if (!string.IsNullOrEmpty(horse.DungTimeScale))
            {
                await client.SendMessage($"Sets the production rate of horse dung to: {horse.DungTimeScale}. Higher is faster.");
                browser.SendConsoleMessage($"baseridableanimal.dungtimescale \"{horse.DungTimeScale}\"");
            }

            return 0;
        }
    }
}
