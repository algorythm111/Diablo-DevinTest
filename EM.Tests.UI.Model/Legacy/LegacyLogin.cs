using EM.Tests.UI.Model.Components;
using log4net;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Legacy
{
    public class LegacyLogin : LoadableComponent<LegacyLogin>
    {
        private static readonly ILog log = LogManager.GetLogger(typeof(LegacyLogin));
        private const string PATH = "/sys/login.aspx";

#pragma warning disable 649
        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_LoginID;
        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_LoginPwd;
        [FindsBy(How = How.Id)]
        private IWebElement _ctl0_Main_LoginBtn;
#pragma warning restore 649

        private IWebDriver driver;

        public LegacyLogin(IWebDriver driver)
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

        public LegacyLogin EnterUsername(string value)
        {
            log.Debug($"LegacyLogin.EnterUsername({value})");
            _ctl0_Main_LoginID.Set(value);
            return this;
        }

        public LegacyLogin EnterPassword(string value)
        {
            log.Debug($"LegacyLogin.EnterPassword({value})");
            _ctl0_Main_LoginPwd.Set(value);
            return this;
        }

        protected void ClickLogin()
        {
            log.Debug("LegacyLogin.ClickLogin()");
            _ctl0_Main_LoginBtn.ClickOnceReady();
        }

        public LegacyLoginRole Login()
        {
            ClickLogin();
            return new LegacyLoginRole(driver);
        }
    }
}