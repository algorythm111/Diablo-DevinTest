using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration
{
    public class EsppIntegrations : BaseEmPage<EsppIntegrations>
    {
        private const string PATH = "/EM/Administration/Status/Index";
        private const string FRAGMENT = "/ESPPIntegrations";

        public static class Column
        {
            public const string ScheduleName = "SCHEDULE NAME";
        }

        private ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public EsppIntegrationsActions Actions { get; }

        public EsppIntegrations(IWebDriver driver)
            : this(driver, null) { }

        public EsppIntegrations(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new EsppIntegrationsActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            EnsureUrl(PATH, FRAGMENT);
            ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
            return true;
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
    }
}
