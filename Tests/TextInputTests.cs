using SeleniumAssignment.Page;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAssignment.Page;

namespace SeleniumAssignment.Test
{
    [TestFixture]
    public class TextInputTests
    {
        private IWebDriver driver;
        private TextInputPage textInputPage;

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

            textInputPage = new TextInputPage(driver);
        }

        [Test]
        [TestCase("MyNewButton")]
        public void TC001_1_TextInput_Verification(string buttonName)
        {
            textInputPage.NavigateTo();

            Assert.That(textInputPage.IsInputDisplayed(),
                Is.True,
                "Text input box should be visible.");

            textInputPage.EnterButtonText(buttonName);
            textInputPage.ClickButton();

            string actualText = textInputPage.GetButtonText();

            Assert.That(actualText,
                Is.EqualTo(buttonName),
                "Button text did not change correctly.");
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
