using EM.Tests.UI.Model.Components;
using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyLoginCompany : LoadableComponent<LegacyLoginCompany>
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LegacyLoginCompany));
        private const string PATH = "/sys/logincompany.aspx";

#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_Company;

        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_ContinueBtn;

#pragma warning restore 649

        private readonly IWebDriver driver;

        public LegacyLoginCompany(IWebDriver driver)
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

        public LegacyLoginCompany SelectCompany(string value)
        {
            log.Debug($"LegacyLoginCompany.SelectCompany({value})");
            _ctl0_Main_Company.Set(value);
            return this;
        }

        protected void ClickContinue()
        {
            log.Debug("LegacyLoginCompany.ClickContinue()");
            _ctl0_Main_ContinueBtn.ClickOnceReady();
        }

        public LegacyHome Continue()
        {
            ClickContinue();
            return new LegacyHome(driver).Load();
        }
    }
}