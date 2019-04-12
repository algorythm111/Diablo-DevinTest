using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ConfirmationModal : BaseComponent
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.XPath, Using = "//button[text()='Yes']")]
        private IWebElement yesButton; // yes

#pragma warning restore 619
        #endregion

        private readonly IWebDriver driver;

        public ConfirmationModal(IWebDriver driver)
            : base(driver)
        {
            this.driver = driver;
        }


        public ReportsLoader Yes()
        {
            yesButton.Click();
            return new ReportsLoader(driver, null).Load();
        }
    }
}