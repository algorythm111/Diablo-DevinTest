using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.EsppVolatilityRate
{
    public class EsppVolatilityRateList : BaseEmPage<EsppVolatilityRateList>
    {
        private const string PATH = "/em/Settings/EsppVolatilityRate/Index";

        public static class Column
        {
            public const string EffectiveDate = "Effective Date";
            public const string SecurityName = "Security Name";
            public const string VolatilityRate = "Volatility Rate";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridElement;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppVolatilityRateListActions Actions { get; }

        public EsppVolatilityRateList(IWebDriver driver)
            : this(driver, null) { }

        public EsppVolatilityRateList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridElement);
            Actions = new EsppVolatilityRateListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppVolatilityRateList] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
            Grid.Load();
        }
    }
}
