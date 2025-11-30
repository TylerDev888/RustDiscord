using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Common
{
    public class GPortalBrowser : IDisposable
    {
        private IWebDriver _driver { get; }
        private GPortalBrowserConfig _config { get; set; }

        public GPortalBrowser(GPortalBrowserConfig config) 
        {
            _config = config;

            var chromeOptions = new ChromeOptions();

            if (_config.RunHeadless)
            {
                chromeOptions.AddArgument("--headless");
                chromeOptions.AddArgument("--disable-gpu");
            }

            _driver = new ChromeDriver(chromeOptions);
        }
        public Task LoginAysnc()
        {
            // Navigate to a website
            _driver.Navigate().GoToUrl("https://auth.g-portal.com/auth/realms/master/protocol/openid-connect/auth?client_id=website&redirect_uri=https%3A%2F%2Fwww.g-portal.com%2Fen&state=ec1a9cab-2ebc-4bc0-8bee-b6a488568ae8&response_mode=query&response_type=code&scope=openid%20email%20profile%20gportal");

            // Find an input element by its name and enter text
            IWebElement inputElement = _driver.FindElement(By.Name("username"));
            inputElement.SendKeys(_config.Username);

            // Find a password input element and enter a password
            IWebElement passwordElement = _driver.FindElement(By.Name("password"));
            passwordElement.SendKeys(_config.Password);

            // Find the login button and click it
            IWebElement loginButton = _driver.FindElement(By.Name("login"));
            loginButton.Click();

            Thread.Sleep(5000);

            return Task.CompletedTask;
        }
        public void NavigateToConsole()
        {
            _driver.Navigate().GoToUrl("https://www.g-portal.com/int/server/rust-console/1230959/console");

            Thread.Sleep(3000);
        }
        public List<string> GetConsoleLines()
        {
            var container = _driver.FindElement(By.CssSelector(".tw-bg-gp-midnight-1"));

            var lines = container.FindElements(By.TagName("div"))
                .Select(x => x.Text)
                .ToList();

            return lines;
        }
        public void SendConsoleMessage(string message)
        {
            IWebElement inputElement = _driver.FindElement(By.Name("console-input-message"));
            inputElement.SendKeys(message);

            var sendBtn = _driver.FindElements(By.TagName("button"))
                .First(x => x.Text.ToLower().Contains("send"));

            sendBtn.Click();
        }

        public void RestartServer()
        {
            var sendBtn = _driver.FindElements(By.TagName("button"))
                .First(x => x.Text.ToLower().Contains("restart"));
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
