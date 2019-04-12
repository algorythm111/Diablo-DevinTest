using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Plans
{
    public class EsppPlansList : BaseEmPage<EsppPlansList>
    {
        private const string PATH = "/em/Settings/EsppPlans/Index";
        private const string FRAGMENT = "/plans";

        public static class Column
        {
            public static readonly string PlanName = "PLAN NAME";
            public static readonly string PlanNumber = "PLAN NUMBER";
        }

#pragma warning disable 649
        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridElement;
#pragma warning restore 649

        private readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public EsppPlansListActions Actions { get; }

        public EsppPlansList(IWebDriver driver)
            : this(driver, null) { }

        public EsppPlansList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridElement);
            Actions = new EsppPlansListActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);

            //if (!driver.CurrentPathEqualsTo(PATH))
            //{
            //    UnableToLoadMessage = "[EsppPlansList] Invalid path";
            //    return false;
            //}

            //if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            //{
            //    UnableToLoadMessage = "[EsppPlansList] Invalid fragment";
            //    return false;
            //}

            if (!gridElement.IsDisplayed())
            {
                UnableToLoadMessage = "[EsppPlansList] Grid is not displayed";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[EsppPlansList] Spinner is displayed";
                return false;
            }
            log.Debug("[EsppPlansList] Loaded");
            return true;
        }

        protected override void ExecuteLoad()
        {
            log.Debug("[EsppPlansList] ExecuteLoad()");
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH, FRAGMENT);
            }
            Grid.Load();
        }

        public EsppPlanDetailProfile Open(string name)
        {
            Grid.ClickRowWhere(Column.PlanName, name);
            return new EsppPlanDetailProfile(driver).Load();
        }
    }
}
