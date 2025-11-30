using CommandLine;
using CommandLine.Text;
using Common;
using Common.Verbs;
using Discord;
using Discord.WebSocket;
using Newtonsoft.Json;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.DevTools.V118.CSS;
using OpenQA.Selenium.DevTools.V118.ServiceWorker;
using OpenQA.Selenium.Interactions;
using System;
using System.Diagnostics;
using System.Globalization;
using System.Linq;
using System.Reflection;
using System.Text.Json;
using System.Text.RegularExpressions;
using System.Threading.Tasks;


class Program
{
    private static RustDiscordBot _rustDiscordBot = new RustDiscordBot();

    static async Task Main(string[] args)
    {
        _rustDiscordBot = new RustDiscordBot();
        await _rustDiscordBot.StartAsync();
        await Task.Delay(-1);
    }
}