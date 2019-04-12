using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppNotifications
{
    public class EsppNotificationCernterProfile : BaseEmPage<EsppNotificationCernterProfile>
    {
        private const string PATH = "/em/Administration/ESPPNotifications/Index";
        private const string FRAGMENT = "/Profile";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement defaultFromAddress;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public EsppNotificationCernterProfile(IWebDriver driver)
            : this(driver, null) { }

        public EsppNotificationCernterProfile(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(defaultFromAddress);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppNotificationCernterProfile] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
