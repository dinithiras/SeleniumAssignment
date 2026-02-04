using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumAssignment.Page
{
    public class ClientDelayPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public ClientDelayPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(20));
        }

        private By TriggerButton = By.Id("ajaxButton");
        private By SuccessBanner = By.CssSelector(".bg-success");

        public void NavigateTo()
        {
            driver.Navigate().GoToUrl("https://uitestingplayground.com/clientdelay");
        }

        public bool IsButtonVisible()
        {
            return wait.Until(
                ExpectedConditions.ElementIsVisible(TriggerButton)).Displayed;
        }

        public void ClickTriggerButton()
        {
            wait.Until(
                ExpectedConditions.ElementToBeClickable(TriggerButton)).Click();
        }

        public string GetSuccessMessageText()
        {
            IWebElement banner = wait.Until(
                ExpectedConditions.ElementIsVisible(SuccessBanner));

            return banner.Text;
        }
    }
}
