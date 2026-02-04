using System;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;

namespace SeleniumAssignment.Page
{
    public class AlertsPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public AlertsPage(IWebDriver driver)
        {
            this.driver = driver;
            this.wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private readonly By AlertBtn = By.Id("alertButton");
        private readonly By ConfirmBtn = By.Id("confirmButton");
        private readonly By PromptBtn = By.Id("promptButton");

        public void NavigateTo() => driver.Navigate().GoToUrl("https://uitestingplayground.com/alerts");

        public bool AreButtonsVisible() =>
            wait.Until(ExpectedConditions.ElementIsVisible(AlertBtn)).Displayed &&
            driver.FindElement(ConfirmBtn).Displayed &&
            driver.FindElement(PromptBtn).Displayed;

        public void ClickAlertButton() => driver.FindElement(AlertBtn).Click();
        public void ClickConfirmButton() => driver.FindElement(ConfirmBtn).Click();
        public void ClickPromptButton() => driver.FindElement(PromptBtn).Click();

        public string GetAlertTextAndAccept()
        {
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            string text = alert.Text;
            alert.Accept();
            return text ?? string.Empty;
        }

        public void EnterTextAndAccept(string text)
        {
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            alert.SendKeys(text);
            alert.Accept();
        }

        public void HandleConfirm(bool accept)
        {
            IAlert alert = wait.Until(ExpectedConditions.AlertIsPresent());
            if (accept) alert.Accept();
            else alert.Dismiss();
        }
    }
}