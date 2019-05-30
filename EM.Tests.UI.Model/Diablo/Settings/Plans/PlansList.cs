using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class PlansList : BaseEmPage<PlansList>
    {
        private const string PATH = "/em/Settings/Plan/Index";
        private const string FRAGMENT = "/Profile";

        public static class Column
        {
            public const string PlanName = "PLAN NAME";
            public const string Id = "ID #";
            public const string SecurityName = "SECURITY NAME";
            public const string EffectiveDate = "EFFECTIVE DATE";
            public const string CurrentReserveShares = "CURRENT RESERVE SHARES";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridElement;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public PlansListActions Actions { get; }

        public PlansList(IWebDriver driver)
            : this(driver, null) { }

        public PlansList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridElement);
            Actions = new PlansListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[PlansList] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[PlansList] Invalid fragment";
                return false;
            }
            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[PlansList] Spinner is displayed";
                return false;
            }
            log.Debug("[PlansList] Loaded");
            return true;
        }

        public IDictionary<string, string> GetPlan(int v)
        {
            return Grid.GetRow(v);
        }

        protected override void ExecuteLoad()
        {
            log.Debug("[PlansList] ExecuteLoad()");
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        public PlanDetailsGeneral OpenPlan(int index)
        {
            Grid.ClickRow(index);
            return new PlanDetailsGeneral(driver).Load();
        }

        public PlansList SelectPlansByName(string name)
        {
            Grid.SelectAllWhere(PlansList.Column.PlanName, name);
            return this;
        }

        public PlanDetailsGeneral OpenPlan(string name)
        {
            Grid.FilterReset(PlansList.Column.PlanName, name);
            Grid.ClickRowWhere(PlansList.Column.PlanName, name);
            return new PlanDetailsGeneral(driver).Load();
        }

        public PlansList FilterByName(string value)
        {
            Grid.FilterReset(PlansList.Column.PlanName, value);
            return this;
        }

        public PlansList FilterById(string value)
        {
            Grid.FilterReset(PlansList.Column.Id, value);
            return this;
        }
    }
}
