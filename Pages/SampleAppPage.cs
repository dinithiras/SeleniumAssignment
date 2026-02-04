using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumAssignment.Page
{
    public class SampleAppPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        private readonly string url = "https://uitestingplayground.com/sampleapp";

        private By usernameField = By.Name("UserName");
        private By passwordField = By.Name("Password");
        private By loginButton = By.Id("login");
        private By statusMessage = By.Id("loginstatus");

        public SampleAppPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        public void NavigateTo()
        {
            driver.Navigate().GoToUrl(url);
        }

        public void Login(string username, string password)
        {
            wait.Until(ExpectedConditions.ElementIsVisible(usernameField)).Clear();
            driver.FindElement(usernameField).SendKeys(username);

            driver.FindElement(passwordField).Clear();
            driver.FindElement(passwordField).SendKeys(password);

            driver.FindElement(loginButton).Click();
        }

        public string GetStatusText()
        {
            return wait.Until(
                ExpectedConditions.ElementIsVisible(statusMessage)).Text;
        }

        public bool AreElementsDisplayed()
        {
            return wait.Until(ExpectedConditions.ElementIsVisible(usernameField)).Displayed
                && driver.FindElement(passwordField).Displayed
                && driver.FindElement(loginButton).Displayed;
        }
    }
}
