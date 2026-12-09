using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace LabWork13.Tests
{
    public class WebUiTests : IDisposable
    {
        private const string BaseUrl = "http://localhost:5069/";
        private readonly IWebDriver _driver;
        private readonly WebDriverWait _wait;

        public WebUiTests()
        {
            var options = new ChromeOptions();
            options.AddArgument("--window-size=1280,900");

            _driver = new ChromeDriver(options);
            _wait = new WebDriverWait(_driver, TimeSpan.FromSeconds(10));
        }

        [Fact]
        public void LoginAndAddAnime_NewRecordAppearsInCatalog()
        {
            string username = "ispp4112";
            string newTitle = $"Steins;Gate {Guid.NewGuid().ToString("N")[..6]}";
            string newGenre = "Фантастика";
            string newYear = "2011";
            string newRating = "9.1";

            _driver.Navigate().GoToUrl(BaseUrl);

            var usernameInput = _wait.Until(d => d.FindElement(By.Id("username")));
            usernameInput.Clear();
            usernameInput.SendKeys(username);

            _driver.FindElement(By.Id("login-button")).Click();

            _wait.Until(d =>
                d.FindElement(By.Id("auth-status")).GetAttribute("data-authenticated") == "true");

            _driver.FindElement(By.Id("title")).SendKeys(newTitle);
            _driver.FindElement(By.Id("genre")).SendKeys(newGenre);
            _driver.FindElement(By.Id("year")).SendKeys(newYear);
            _driver.FindElement(By.Id("rating")).SendKeys(newRating);

            _driver.FindElement(By.Id("add-anime-button")).Click();

            _wait.Until(d =>
            {
                var status = d.FindElement(By.Id("request-status"));
                return status.GetAttribute("data-action") == "create"
                    && status.GetAttribute("data-code") == "201";
            });

            _wait.Until(d => d.FindElement(By.Id("anime-list")).Text.Contains(newTitle));

            string authText = _driver.FindElement(By.Id("auth-status")).Text;
            Assert.Contains(username, authText);

            string catalogText = _driver.FindElement(By.Id("anime-list")).Text;
            Assert.Contains(newTitle, catalogText);
            Assert.Contains(newGenre, catalogText);
            Assert.Contains(newYear, catalogText);
        }

        public void Dispose()
        {
            _driver.Quit();
            _driver.Dispose();
        }
    }
}
