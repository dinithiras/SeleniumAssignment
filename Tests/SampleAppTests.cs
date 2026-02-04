using SeleniumAssignment.Page;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using SeleniumAssignment.Page;

namespace SeleniumAssignment.Test
{
    [TestFixture]
    public class SampleAppTests
    {
        private IWebDriver driver;
        private SampleAppPage page;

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

            page = new SampleAppPage(driver);
        }

        [Test, Description("TC002_1")]
        public void VerificationOfPage()
        {
            page.NavigateTo();

            Assert.That(page.AreElementsDisplayed(),
                Is.True,
                "Some elements are missing on the page");
        }

        [Test, Description("TC002_2")]
        public void SuccessfulLogin()
        {
            page.NavigateTo();
            page.Login("TestUser", "pwd");

            string status = page.GetStatusText();

            Assert.That(status,
                Is.EqualTo("Welcome, TestUser!"),
                "Login status mismatch");
        }

        [Test, Description("TC002_3")]
        public void UnsuccessfulLogin()
        {
            page.NavigateTo();
            page.Login("TestUser", "wrong_pass");

            string status = page.GetStatusText();

            Assert.That(status,
                Is.EqualTo("Invalid username/password"),
                "Error status mismatch");
        }

        [TearDown]
        public void Teardown()
        {
            if (driver != null)
            {
                driver.Quit();
                driver.Dispose();
            }
        }
    }
}
