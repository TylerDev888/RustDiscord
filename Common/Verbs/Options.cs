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
    [Verb("Options", isDefault:true, HelpText = VerbDescriptions.Options)]
    public class Options
    {
        [Option('v', "verbose", HelpText = "Enable verbose mode")]
        public bool Verbose { get; set; }

        public static async Task<int> Run(Options opts, RustDiscordConnection client, GPortalBrowser browser)
        {
            return 0;
        }
    }
}
