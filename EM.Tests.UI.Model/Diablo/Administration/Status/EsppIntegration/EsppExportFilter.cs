using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Administration.Status.EsppIntegration
{
    public class EsppExportFilter : BaseEmPage<EsppExportFilter>
    {
        private const string PATH = "/EM/Administration/Status/Index";
        private const string FRAGMENT = "/ESPPExportFilter";

        public static class Column
        {
            public const string FileIdentifier = "FILE IDENTIFIER";
            public const string Type = "TYPE";
            public const string Filter = "FILTER";
            public const string SiteId = "SITE ID";
            public const string Schedule = "SCHEDULE";
            public const string FileName = "FILE NAME";
            public const string Format = "FORMAT";
            public const string HeaderFooter = "HEADER/FOOTER?";
            public const string HolidayProcessing = "FILE IDENTIFIER";
        }

        private ILoadableComponent parentPage;

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }
        public EsppExportFilterActions Actions { get; }

        public EsppExportFilter(IWebDriver driver)
            : this(driver, null) { }

        public EsppExportFilter(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new EsppExportFilterActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            EnsureUrl(PATH, FRAGMENT);
            ElementDisplayed(gridContainer);
            EnsureSpinnerInactive();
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

        public FileConfigurationModal Open(int index)
        {
            Grid.ClickRow(0);
            return new FileConfigurationModal(driver, false).Load();
        }

        public FileConfigurationModal OpenByFileIdentifier(string identifier)
        {
            Grid.FilterReset(Column.FileIdentifier, identifier);
            return Open(0);
        }
    }
}
