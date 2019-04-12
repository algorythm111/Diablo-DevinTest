using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Login;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;

namespace EM.Tests.UI.Model.Diablo.SharedPages
{
    public class SessionTimeout : BaseEmPage<SessionTimeout>
    {
        private const string PATH = "/em/Account/SessionTimeout";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "FormInstr")]
        private IWebElement FormInstr;

        [FindsBy(How = How.CssSelector, Using = "a[href='/em/account/login']")]
        private IWebElement login;

#pragma warning restore 649
        #endregion

        public bool LoginDisplayed => login.IsDisplayed();

        public SessionTimeout(IWebDriver driver)
            : base(driver)
        {
        }

        protected override void ExecuteLoad()
        {
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(FormInstr);

            return true;
        }

        public string Message => FormInstr.Text;

        public LoginPage Login()
        {
            login.Click();
            return new LoginPage(driver).Load();
        }
    }
}
