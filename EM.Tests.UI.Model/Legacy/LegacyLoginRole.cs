using EM.Tests.UI.Model.Components;
using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyLoginRole : LoadableComponent<LegacyLoginRole>
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LegacyLoginRole));
        private const string PATH = "/sys/loginrole.aspx";

#pragma warning disable 649
        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_ddlRole;
        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_ContinueBtn;
#pragma warning restore 649

        private readonly IWebDriver driver;

        public LegacyLoginRole(IWebDriver driver)
        {
#pragma warning disable CS0618 // Type or member is obsolete
            PageFactory.InitElements(driver, this);
#pragma warning restore CS0618 // Type or member is obsolete

            this.driver = driver;
        }

        protected override void ExecuteLoad()
        {
            driver.Open(PATH);
        }

        protected override bool EvaluateLoadedStatus()
        {
            return driver.CurrentPathEqualsTo(PATH);
        }

        public LegacyLoginRole SelectRole(string value)
        {
            log.Debug($"LegacyLoginRole.SelectRole({value})");
            _ctl0_Main_ddlRole.Set(value);
            return this;
        }

        protected void ClickContinue()
        {
            log.Debug("LegacyLoginRole.ClickContinue()");
            _ctl0_Main_ContinueBtn.ClickOnceReady();
        }

        public LegacyLoginCompany Continue()
        {
            ClickContinue();
            return new LegacyLoginCompany(driver).Load();
        }

        public LegacyCompanyList ContinueToCompanyList()
        {
            ClickContinue();
            return new LegacyCompanyList(driver).Load();
        }
    }
}