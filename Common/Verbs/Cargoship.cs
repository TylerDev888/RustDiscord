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
    [Verb("cargoship", HelpText = VerbDescriptions.Cargoship)]
    public class CargoShip
    {
        [Option("SpeedScale", HelpText = "Controls the speed of the Cargo Ship. Clamped to 5.")]
        public string SpeedScale { get; set; }

        [Option("EgressDuration", HelpText = "Controls the time taken for the Cargo Ship to leave the map once its event has ended.")]
        public string EgressDuration { get; set; }

        [Option("EventDuration", HelpText = "Controls the amount of time the Cargo Ship is active on the map for.")]
        public string EventDuration { get; set; }

        [Option("EventEnabled", HelpText = "Toggles the Cargo Ship event as a whole.")]
        public string EventEnabled { get; set; }

        [Option("LootRoundSpacing", HelpText = "Controls how often Code Locked Crates spawn on the Cargo Ship.")]
        public string LootRoundSpacing { get; set; }

        [Option("LootRounds", HelpText = "Controls how many times Code Locked Crates spawn on the Cargo Ship.")]
        public string LootRounds { get; set; }

        [Option("ScientistOnboardCheck", HelpText = "Toggles scientist spawning on the Cargo Ship.")]
        public string ScientistOnboardCheck { get; set; }

        public static async Task<int> Run(CargoShip opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(opts.SpeedScale))
            {
                await client.SendMessage("Controls the speed of the Cargo Ship. Clamped to 5.");
                browser.SendConsoleMessage($"cargoshipdynamic.cargoship_speed_scale \"{opts.SpeedScale}\"");
            }

            if (!string.IsNullOrEmpty(opts.EgressDuration))
            {
                await client.SendMessage("Controls the time taken for the Cargo Ship to leave the map once its event has ended.");
                browser.SendConsoleMessage($"cargoships.egress_duration_minutes \"{opts.EgressDuration}\"");
            }

            if (!string.IsNullOrEmpty(opts.EventDuration))
            {
                await client.SendMessage("Controls the amount of time the Cargo Ship is active on the map for.");
                browser.SendConsoleMessage($"cargoships.event_duration_minutes \"{opts.EventDuration}\"");
            }

            if (!string.IsNullOrEmpty(opts.EventEnabled))
            {
                await client.SendMessage("Toggles the Cargo Ship event as a whole.");
                browser.SendConsoleMessage($"cargoships.event_enabled \"{opts.EventEnabled}\"");
            }

            if (!string.IsNullOrEmpty(opts.LootRoundSpacing))
            {
                await client.SendMessage("Controls how often Code Locked Crates spawn on the Cargo Ship.");
                browser.SendConsoleMessage($"cargoships.loot_round_spacing_minutes \"{opts.LootRoundSpacing}\"");
            }

            if (!string.IsNullOrEmpty(opts.LootRounds))
            {
                await client.SendMessage("Controls how many times Code Locked Crates spawn on the Cargo Ship.");
                browser.SendConsoleMessage($"cargoships.loot_rounds \"{opts.LootRounds}\"");
            }

            if (!string.IsNullOrEmpty(opts.ScientistOnboardCheck))
            {
                await client.SendMessage("Toggles scientist spawning on the Cargo Ship.");
                browser.SendConsoleMessage($"cargoships.scientist_onboard_check \"{opts.ScientistOnboardCheck}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
    }
}
