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
    [Verb("chat", HelpText = VerbDescriptions.Chat)]
    public class Chat
    {
        [Option("EnableChat", HelpText = "Toggles the chat in-game.")]
        public string EnableChat { get; set; }

        [Option("LogChatMessages", HelpText = "Toggles printing the in-game chat to the console.")]
        public string LogChatMessages { get; set; }

        public static async Task<int> Run(Chat chat, RustDiscordConnection client, GPortalBrowser browser)
        {
            if (!string.IsNullOrEmpty(chat.EnableChat))
            {
                await client.SendMessage("Toggles the chat in-game.");
                browser.SendConsoleMessage($"chat.enabled \"{chat.EnableChat}\"");
            }

            if (!string.IsNullOrEmpty(chat.LogChatMessages))
            {
                await client.SendMessage("Toggles printing the in-game chat to the console.");
                browser.SendConsoleMessage($"chat.serverlog \"{chat.LogChatMessages}\"");
            }
            return 0;
        }
    }
}
