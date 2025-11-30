using CommandLine.Text;
using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common.Verbs
{
    [Verb("gambling", HelpText = VerbDescriptions.Gambling)]
    public class Gambling
    {
        [Option("ForceColour", HelpText = "Forces the Gambling Wheel to land on the chosen colour: Yellow = \"0\"Green = \"1\"Blue = \"2\"Purple = \"3\"Red = \"4\"Random = \"-1\".")]
        public string ForcedBigWheelHitType { get; set; }
        [Option("SpinFrequency", HelpText = "Defines how often the Gambling Wheel spins. Lower is faster. (Int is a whole number).")]
        public string SpinFrequency { get; set; }

        public static async Task<int> Run(Gambling gambling, Common.RustDiscordConnection client, Common.GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(gambling.ForcedBigWheelHitType))
            {
                var colour = "";

                switch (gambling.ForcedBigWheelHitType)
                {
                    case "-1":
                        colour = "Random";
                        break;
                    case "0":
                        colour = "Yellow";
                        break;
                    case "1":
                        colour = "Green";
                        break;
                    case "2":
                        colour = "Blue";
                        break;
                    case "3":
                        colour = "Purple";
                        break;
                    case "4":
                        colour = "Red";
                        break;
                }

                await client.SendMessage($"Forced the big wheel to land on the colour: {colour}.");
                browser.SendConsoleMessage($"bigwheelgame.forcedbigwheelhittype \"{gambling.ForcedBigWheelHitType}\"");
            }
            else if (!string.IsNullOrEmpty(gambling.SpinFrequency))
            {
                await client.SendMessage($"Set the spin frequency to: {gambling.SpinFrequency}.");
                browser.SendConsoleMessage($"bigwheelgame.spinfrequencyseconds \"{gambling.SpinFrequency}\"");
            }
            else
            {
                await client.SendMessage("No command found. Try using the --help option.");
            }
            return 0;
        }
    }
}
