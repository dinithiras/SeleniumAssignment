using SeleniumAssignment.Page;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAssignment.Page;

namespace SeleniumAssignment.Test
{
    [TestFixture]
    public class ClientDelayTests
    {
        private IWebDriver driver;
        private ClientDelayPage delayPage;

        [SetUp]
        public void Setup()
        {
            ChromeOptions options = new ChromeOptions();

            // 🔥 FIX: bypass "Your connection is not private"
            options.AddArgument("--ignore-certificate-errors");
            options.AddArgument("--ignore-ssl-errors=yes");
            options.AddArgument("--allow-insecure-localhost");
            options.AddArgument("--disable-notifications");

            driver = new ChromeDriver(options);
            driver.Manage().Window.Maximize();

            delayPage = new ClientDelayPage(driver);
        }

        [Test]
        [Description("TC003_1 - Client Side Delay - Verification of the page")]
        public void TC003_1_ClientSideDelay_Verification()
        {
            delayPage.NavigateTo();

            Assert.That(delayPage.IsButtonVisible(),
                Is.True,
                "Button to trigger logic is not visible.");

            delayPage.ClickTriggerButton();

            string expectedMessage = "Data calculated on the client side.";
            string actualMessage = delayPage.GetSuccessMessageText();

            Assert.That(actualMessage,
                Is.EqualTo(expectedMessage),
                "The success banner text does not match.");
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
