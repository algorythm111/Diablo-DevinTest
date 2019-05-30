using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Securities
{
    public class SecuritiesList : BaseEmPage<SecuritiesList>
    {
        private const string PATH = "/em/Settings/Securities/Index";
        private const string FRAGMENT = "/General";

        public static class Column
        {
            public const string IdNumber = "ID NUMBER";
            public const string SecurityName = "SECURITY NAME";
            public const string TickerSymbol = "TICKER SYMBOL";
            public const string DateCreated = "DATE CREATED";
            public const string AuthorizedShares = "AUTHORIZED SHARES";
            public const string OutstandingShares = "OUTSTANDING SHARES";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public SecuritiesList(IWebDriver driver)
            : this(driver, null) { }

        public SecuritiesList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            // this.FragmentEqual(driver, FRAGMENT);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH/*, FRAGMENT*/);
            }

            Grid.Load();
        }

        /// <summary>
        /// Filter the list by Security Name
        /// </summary>
        /// <param name="value"></param>
        /// <returns></returns>
        public SecuritiesList FilterBySecurityName(string value)
        {
            Grid.FilterReset("SECURITY NAME", value);
            return this;
        }

        public SecurityDetailGeneral Open(string securityName)
        {
            FilterBySecurityName(securityName);
            Grid.ClickRowWhere(SecuritiesList.Column.SecurityName, securityName);
            return new SecurityDetailGeneral(driver).Load();
        }

        public SecurityDetailGeneral Open(int index)
        {
            Grid.ClickRow(index);
            return new SecurityDetailGeneral(driver).Load();
        }

        public SecurityDetailSeedCapital OpenSeedCapital(string securityName)
        {
            FilterBySecurityName(securityName);
            Grid.ClickRowWhere(SecuritiesList.Column.SecurityName, securityName);
            return new SecurityDetailSeedCapital(driver).Load();
        }

        public SecurityDetailSeedCapital OpenSeedCapital(int index)
        {
            Grid.ClickRow(index);
            return new SecurityDetailSeedCapital(driver).Load();
        }

        public SecurityDetailPrices OpenExpectingPrices(int index)
        {
            Grid.ClickRow(index);
            return new SecurityDetailPrices(driver).Load();
        }
    }
}
