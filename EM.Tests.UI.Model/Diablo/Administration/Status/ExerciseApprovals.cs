using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class ExerciseApprovals : BaseEmPage<ExerciseApprovals>
    {
        private const string PATH = "/em/Administration/Status/Index";
        private const string FRAGMENT = "/ExerciseApprovals";

        #region Elements

#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = ".ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649

        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; private set; }

        public ExerciseApprovals(IWebDriver driver)
            : this(driver, null) { }

        public ExerciseApprovals(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            this.Grid = new UiGrid(driver, gridContainer);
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

        protected override bool EvaluateLoadedStatus()
        {
            if (!driver.CurrentPathEqualsTo(PATH))
            {
                UnableToLoadMessage = "[ExerciseApprovals] Invalid path";
                return false;
            }

            if (!driver.CurrentFragmentEqualsTo(FRAGMENT))
            {
                UnableToLoadMessage = "[ExerciseApprovals] Invalid fragment";
                return false;
            }

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[ExerciseApprovals] Spinner is displayed";
                return false;
            }

            return true;
        }

        public static class Column
        {
            public static string Participant = "PARTICIPANT";
            public static string GrantNumber = "GRANT NUMBER";
            public static string ExerciseDate = "EXERCISE DATE";
            public static string SharesExercised = "SHARES EXERCISED";
            public static string SameDaySalesShares = "SAME DAY SALES SHARES";
            public static string Approve = "APPROVE";
            public static string Deny = "DENY";
        }
    }
}
