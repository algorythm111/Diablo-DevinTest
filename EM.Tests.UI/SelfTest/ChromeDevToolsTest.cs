using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Remote;

namespace EM.Tests.UI.SelfTest
{
    [Category(TestCategory.SelfTest)]
    public class ChromeDevToolsTest
    {
        RemoteWebDriver driver;
        ChromeDevTools devTools;

        [SetUp]
        public void SetUp()
        {
            driver = DriverManager.Start(Browser.Chrome, true);
            devTools = new ChromeDevTools(driver);
        }

        [TearDown]
        public void TearDown()
        {
            if (driver != null) driver.Quit();
        }

        [Test]
        public void TestCaptureScreenshot()
        {
            driver.Navigate().GoToUrl("https://www.google.com.ua/search?q=sfdsf&oq=sfdsf&aqs=chrome..69i57j69i60l5.367j0j4&sourceid=chrome&ie=UTF-8");
            var response = devTools.CaptureFullSizeScreenshot();
            new Screenshot(response.Data).SaveAsFile("e:/screenshot.png");
        }

        [Test]
        public void SetIgnoreCertificateErrors()
        {
            devTools.SetIgnoreCertificateErrors(true);
        }

        [Test]
        public void BrowserGetVersion()
        {
            var r = devTools.BrowserGetVersion();
            Assert.That(r.Product, Does.Contain("Chrome"));
        }

        [Test]
        public void GetBrowserCommandLine()
        {
            var r = devTools.GetBrowserCommandLine();
            Assert.That(r.Arguments, Is.Not.Empty.And.All.Not.Empty);
        }
    }
}
