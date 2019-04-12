using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Administration.Status
{
    public class Section16EventLog : BaseEmPage<Section16EventLog>
    {
        private const string PATH = "/em/Administration/Status/Index";
        private const string FRAGMENT = "/Section16EventLog";

        #region Elements

#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "[ng-form='s16EventForm']")]
        private IWebElement s16EventForm;

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649

        #endregion

        readonly ILoadableComponent parentPage;

        public UiGrid Grid { get; }

        public Section16EventLog(IWebDriver driver)
            : this(driver, null) { }

        public Section16EventLog(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(30))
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
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(s16EventForm);
            this.ElementDisplayed(gridContainer);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[Section16EventLog] Spinner is displayed";
                return false;
            }

            return true;
        }
    }
}
