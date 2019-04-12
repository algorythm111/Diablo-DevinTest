using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Misc;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyHome : BaseLegacyPage<LegacyHome>
    {
        private const string PATH = "/sys/default.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "a.headercontact")]
        private IWebElement headercontact;

        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_homepagemsg;

#pragma warning restore 649
        #endregion

        public LegacyNavBar NavBar { get; }

        private readonly ILoadableComponent parentPage;

        public LegacyHome(IWebDriver driver)
            : this(driver, null)
        { }

        public LegacyHome(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            NavBar = new LegacyNavBar(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(_ctl0_Main_homepagemsg);
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
            }
        }

        public ContactUs ContactUs()
        {
            headercontact.Click();
            return new ContactUs(driver).Load();
        }
    }
}
