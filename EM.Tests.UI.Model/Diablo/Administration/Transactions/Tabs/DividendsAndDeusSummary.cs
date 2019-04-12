using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs
{
    public class DividendsAndDeusSummary : BaseEmPage<DividendsAndDeusSummary>
    {
        const string PATH = "/em/Administration/Transactions/Index";
        const string FRAGMENT = "/Transactions/Dividends/Summary";

        public static class Column
        {
            public static readonly string DivDeIdentifier = "DIV/DE IDENTIFIER";
            public static readonly string UnderlyingSharesHeld = "UNDERLYING SHARES HELD";
            public static readonly string TotalSharesPaid = "TOTAL SHARES PAID";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "a[ui-sref='Transactions.Dividends.Summary'].tab-title-active")]
        private IWebElement activeTabElement;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public DividendsAndDeusSummary(IWebDriver driver)
            : this(driver, null) { }

        public DividendsAndDeusSummary(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(activeTabElement);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DividendsAndDeusSummary] Spinner is displayed";
                return false;
            }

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

        public DividendDEUDetail OpenFirst()
        {
            Grid.ClickRow(0);
            return new DividendDEUDetail(driver).Load();
        }
    }
}
