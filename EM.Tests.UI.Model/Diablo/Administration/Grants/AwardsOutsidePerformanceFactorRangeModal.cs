using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Administration.Grants
{
    public class AwardsOutsidePerformanceFactorRangeModal : Modal<AwardsOutsidePerformanceFactorRangeModal>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".modal-dialog .card-body list-page[Name='Records'] .ui-grid-container")]
        private IWebElement grid;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        public AwardsOutsidePerformanceFactorRangeModal(IWebDriver driver)
            : base(driver)
        {
            Grid = new UiGrid(driver, grid);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(grid);

            return base.EvaluateLoadedStatus();
        }

        public void Exit() => ClickExit();

        public AwardsOutsidePerformanceFactorRangeModal FilterByGrantNumber(string grantNumber)
        {
            Grid.FilterReset(Column.GrantNumber, grantNumber);
            return this;
        }

        public static class Column
        {
            public static readonly string Name = "NAME";
            public static readonly string ParticipantId = "PARTICIPANT ID";
            public static readonly string GrantNumber = "GRANT NUMBER";
            public static readonly string GrantType = "GRANT TYPE";
            public static readonly string GrantDate = "GRANT DATE";
            public static readonly string Plan = "PLAN";
            public static readonly string VestDate = "VEST DATE";
            public static readonly string MinPerformanceFactor = "MIN PERFORMANCE FACTOR";
            public static readonly string MaxPerformanceFactor = "MAX PERFORMANCE FACTOR";
        }
    }
}
