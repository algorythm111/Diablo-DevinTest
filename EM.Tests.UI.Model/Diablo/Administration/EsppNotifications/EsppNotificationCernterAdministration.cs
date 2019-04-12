using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.EsppNotifications
{
    public class EsppNotificationCernterAdministration : BaseEmPage<EsppNotificationCernterAdministration>
    {
        private const string PATH = "/em/Administration/ESPPNotifications/Index";
        private const string FRAGMENT = "/Administration";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;
        public UiGrid Grid;

        public EsppNotificationCernterAdministration(IWebDriver driver)
            : this(driver, null) { }

        public EsppNotificationCernterAdministration(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppNotificationCernterAdministration] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
