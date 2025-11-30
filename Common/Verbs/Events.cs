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
    [Verb("event", HelpText = VerbDescriptions.Event)]
    public class Events
    {
        [Option("Active", HelpText = "Lists all events that are active on the server.")]
        public string? ActiveEvent { get; set; }
        [Option("CoolDownTime", HelpText = "Lists the current cooldowns for the specified event. Leave blank to list all events.")]
        public string? CoolDownTime { get; set; }
        [Option("CoolDownTimeMulti", HelpText = "Controls the current cooldown multiplier for the specified event. Lower is faster. Leave blank to list all multipliers for all events on the server.")]
        public string? CoolDownTimeMultiplier { get; set; }
        [Option("RemainingTime", HelpText = "Lists the remaining time left on a certain event. Leave blank for the remaining time on all events.")]
        public string? RemainingTime { get; set; }
        [Option("Stop", HelpText = "Stops the specified event.")]
        public string? StopEvent { get; set; }
        [Option("Trigger", HelpText = "Starts the specified event. Supported events include; 'helicopter', 'chinook', 'cargoship', 'supplydrop'.")]
        public string? TriggerEvent { get; set; }

        public static async Task<int> Run(Events events, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(events.ActiveEvent))
            {
                await client.SendMessage("Fired ActiveEvent");
            }

            else if (!string.IsNullOrEmpty(events.CoolDownTime))
            {
                await client.SendMessage("Fired CoolDownTime");
            }

            else if (!string.IsNullOrEmpty(events.CoolDownTimeMultiplier))
            {
                await client.SendMessage("Fired CoolDownTimeMultiplier");
            }

            else if (!string.IsNullOrEmpty(events.RemainingTime))
            {
                await client.SendMessage("Fired RemainingTime");
            }

            else if (!string.IsNullOrEmpty(events.StopEvent))
            {
                await client.SendMessage("Fired StopEvent");
            }

            else if (!string.IsNullOrEmpty(events.TriggerEvent))
            {
                await client.SendMessage("Fired Trigger Event");
                await GetTriggerCommand(client, browser, events.TriggerEvent);
            }
            else if(!string.IsNullOrEmpty(events.StopEvent))
            {
                await client.SendMessage("Fired StopEvent");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }

            return 0;
        }
        public static async Task GetTriggerCommand(RustDiscordConnection client, GPortalBrowser browser, string triggerEvent)
        {
            switch (triggerEvent) 
            {
                case "supplydrop":
                    browser.SendConsoleMessage("events.triggerevent event_airdrop");
                    break;
                case "chinook":
                    browser.SendConsoleMessage("events.triggerevent event_cargoheli");
                    break;
                case "helicopter":
                    browser.SendConsoleMessage("events.triggerevent event_helicopter");
                    break;
                case "cargoship":
                    browser.SendConsoleMessage("events.triggerevent event_cargoship");
                    break;
                default:
                    await client.SendMessage("Failed to find the event, check that you entered the event name correctly.");
                    break;
            }   
        }
    }
}
