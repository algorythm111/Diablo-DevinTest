using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsDetailPurchasePeriods : BaseEmPage<OfferingPeriodsDetailPurchasePeriods>
    {
        const string PATH_START = "/em/Administration/ESPPOfferingPeriods/Detail/";
        const string FRAGMENT = "/PurchasePeriods";

        public static class Column
        {
            public static readonly string PurchasePeriodNumber = "PURCHASE PERIOD NUMBER";
            public static readonly string BaginDate = "BEGIN DATE";
            public static readonly string EndDate = "END DATE";
            public static readonly string PurchaseDate = "PURCHASE DATE";
            public static readonly string PurchasePrice = "PURCHASE PRICE";
            public static readonly string PurchasesShares = "PURCHASED SHARES";
            public static readonly string PurchaseTotal = "PURCHASE TOTAL";
            public static readonly string ResetDate = "RESET DATE";
            public static readonly string ResetToOPNumber = "RESET TO OP NUMBER";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id, Using = "admin.esppOfferingPeriods")]
        IWebElement adminesppOfferingPeriods;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;
        readonly string path;
        readonly int? id;

        public UiGrid Grid { get; }

        public OfferingPeriodsDetailPurchasePeriods(IWebDriver driver)
            : this(driver, null, null) { }

        public OfferingPeriodsDetailPurchasePeriods(IWebDriver driver, int? id, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.id = id;
            this.path = id == null ? PATH_START : PATH_START + id;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathMatch(path);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);
            this.ElementDisplayed(adminesppOfferingPeriods);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[OfferingPeriodsDetailOfferingPeriods] Spinner is displayed";
                return false;
            }

            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null && id != null)
            {
                parentPage.Load();
                driver.Open(path, FRAGMENT);
            }
            Grid.Load();
        }

    }
}
