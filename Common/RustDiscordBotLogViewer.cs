using CommandLine;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Common
{
    public class RustDiscordBotLogViewer
    {
        private RustDiscordConnection _client;
        private GPortalBrowser _browser;
        private bool _stopConsoleOutput { get; set; } = false;
        private DateTime? _refreshDateTime { get; set; }
        private const int _refreshRate = 1000;

        public RustDiscordBotLogViewer(GPortalBrowser browser, RustDiscordConnection client) 
        {
            _browser = browser;
            _client = client;
        }

        private Line ParseLine(string textLine)
        {
            var datePattern = "([0-9]{2}/[0-9]{2}/[0-9]{4} [0-9]{2}:[0-9]{2}:[0-9]{2})";

            if (Regex.IsMatch(textLine, datePattern))
            {
                var dateString = Regex.Match(textLine, datePattern).Captures[0].Value;
                var dateTime = DateTime.Parse(dateString);

                return new Line { TimeStamp = dateTime, Text = textLine };
            }
            else
            {
                return new Line { TimeStamp = null, Text = textLine };
            }
        }

        public async Task RunAsync()
        {
            while (!_stopConsoleOutput)
            {
                // get the lines in the log from the gportal console page based on the last time we checked
                 var lines = _browser.GetConsoleLines()
                    .Select(x => ParseLine(x))
                    .Where(x => x.TimeStamp > _refreshDateTime)
                    .ToList();

                // send discord messages based on what lines were returned
                foreach (var line in lines)
                {
                    if (!string.IsNullOrWhiteSpace(line.Text))
                    {
                        await _client.SendMessage(line.Text);

                        // set last check dateTime
                        _refreshDateTime = lines?.Last(x => x.TimeStamp != null)?.TimeStamp;
                    }
                }

                await Task.Delay(_refreshRate);
            }
        }
        public void Stop()
        {
            _stopConsoleOutput = true;
        }
    }
}
