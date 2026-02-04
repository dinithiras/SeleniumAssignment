using SeleniumAssignment.Page;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAssignment.Page;
using System;

namespace SeleniumAssignment.Test
{
    [TestFixture]
    public class AlertsTests
    {
        private IWebDriver? driver;
        private AlertsPage? alertsPage;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();
            // Bypass SSL security warnings
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--ignore-ssl-errors=yes");
            options.AddArgument("--no-sandbox");
            options.AddArgument("--disable-dev-shm-usage");

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();
            alertsPage = new AlertsPage(driver);
        }

        [Test, Order(1)]
        public void TC004_1_Alerts_Verification()
        {
            alertsPage?.NavigateTo();
            Assert.That(alertsPage?.AreButtonsVisible(), Is.True, "Alert buttons are not appearing.");
        }

        [Test, Order(2)]
        public void TC004_2_SimpleAlert_Verification()
        {
            alertsPage?.NavigateTo();
            alertsPage?.ClickAlertButton();

            string alertText = alertsPage!.GetAlertTextAndAccept();

            // FIXED: Added \r\n and periods to match the actual alert output exactly
            string expectedText = "Today is a working day.\r\nOr less likely a holiday.";

            Assert.That(alertText.Trim(), Is.EqualTo(expectedText));
        }

        [Test, Order(3)]
        public void TC004_3_ConfirmAlert_Verification()
        {
            alertsPage?.NavigateTo();

            // Test OK
            alertsPage?.ClickConfirmButton();
            alertsPage?.HandleConfirm(true);
            string resultOk = alertsPage!.GetAlertTextAndAccept();
            Assert.That(resultOk, Is.EqualTo("Yes"));

            // Test Cancel
            alertsPage.ClickConfirmButton();
            alertsPage.HandleConfirm(false);
            string resultCancel = alertsPage.GetAlertTextAndAccept();
            Assert.That(resultCancel, Is.EqualTo("No"));
        }

        [Test, Order(4)]
        public void TC004_4_PromptAlert_Verification()
        {
            alertsPage?.NavigateTo();
            string myInput = "AssignmentDone";

            alertsPage?.ClickPromptButton();
            alertsPage?.EnterTextAndAccept(myInput);

            string result = alertsPage!.GetAlertTextAndAccept();
            // Matches your previous log for the prompt result
            Assert.That(result, Is.EqualTo($"User value: {myInput}"));
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}