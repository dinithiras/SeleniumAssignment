using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using SeleniumExtras.WaitHelpers;
using System;

namespace SeleniumAssignment.Page
{
    public class TextInputPage
    {
        private readonly IWebDriver driver;
        private readonly WebDriverWait wait;

        public TextInputPage(IWebDriver driver)
        {
            this.driver = driver;
            wait = new WebDriverWait(driver, TimeSpan.FromSeconds(10));
        }

        private By NewButtonNameInput = By.Id("newButtonName");
        private By UpdatingButton = By.Id("updatingButton");

        public void NavigateTo()
        {
            driver.Navigate().GoToUrl("https://uitestingplayground.com/textinput");
        }

        public void EnterButtonText(string text)
        {
            IWebElement input = wait.Until(
                ExpectedConditions.ElementIsVisible(NewButtonNameInput));

            input.Clear();
            input.SendKeys(text);
        }

        public void ClickButton()
        {
            wait.Until(
                ExpectedConditions.ElementToBeClickable(UpdatingButton)).Click();
        }

        public string GetButtonText()
        {
            return wait.Until(
                ExpectedConditions.ElementIsVisible(UpdatingButton)).Text;
        }

        public bool IsInputDisplayed()
        {
            return wait.Until(
                ExpectedConditions.ElementIsVisible(NewButtonNameInput)).Displayed;
        }
    }
}
