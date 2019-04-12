using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods
{
    public class OfferingPeriodsList : BaseEmPage<OfferingPeriodsList>
    {
        const string PATH = "/EM/Administration/ESPPOfferingPeriods/Index";
        const string FRAGMENT = "/periods";

        public static class Column
        {
            public static readonly string OfferingPeriodNumber = "OFFERING PERIOD NUMBER";
            public static readonly string PlanName = "PLAN NAME";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public OfferingPeriodsList(IWebDriver driver) : this(driver, null) { }

        public OfferingPeriodsList(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(10))
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                return false;
            }

            if (!gridContainer.IsDisplayed())
            {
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

        public OfferingPeriodsDetailsProfile Open(string OfferingPeriodNumber)
        {
            Grid.FilterReset(OfferingPeriodsList.Column.OfferingPeriodNumber, new[] { OfferingPeriodNumber });
            Grid.ClickRowWhere(OfferingPeriodsList.Column.OfferingPeriodNumber, OfferingPeriodNumber);
            return new OfferingPeriodsDetailsProfile(driver).Load();
        }
    }
}
