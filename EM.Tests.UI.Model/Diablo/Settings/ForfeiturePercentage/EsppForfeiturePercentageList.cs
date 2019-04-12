using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.ForfeiturePercentage
{
    public class EsppForfeiturePercentageList : BaseEmPage<EsppForfeiturePercentageList>
    {
        private const string PATH = "/em/Settings/EsppForfeiturePercentage/Index";

        public static class Column
        {
            public static readonly string ExperienceGroup = "Experience Group";
            public static readonly string EffectiveDate = "Effective Date";
            public static readonly string PurchasePeriodMonths = "Purchase Period Months";
            public static readonly string ForfeitureExperiencePercentage = "Forfeiture Experience Percentage";
            public static readonly string StatisticalForfeitureExperiencePercentage = "Statistical Forfeiture Experience Percentage";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppForfeiturePercentageListActions Actions { get; }


        public EsppForfeiturePercentageList(IWebDriver driver) : this(driver, null) { }

        public EsppForfeiturePercentageList(IWebDriver driver, ILoadableComponent parentPage) : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new EsppForfeiturePercentageListActions(driver);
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

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.ElementDisplayed(gridContainer);

            return true;
        }
    }
}
