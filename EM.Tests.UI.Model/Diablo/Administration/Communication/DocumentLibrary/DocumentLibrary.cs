using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;
using System.Linq;

namespace EM.Tests.UI.Model.Diablo.Administration.Communication.DocumentLibrary
{
    public class DocumentLibrary : BaseEmPage<DocumentLibrary>
    {
        private const string PATH = "/em/Administration/Communication/Index";
        private const string FRAGMENT = "/DocumentLibrary";

        public static class Column
        {
            public static readonly string DocumentCode = "DOCUMENT CODE";
            public static readonly string Category = "CATEGORY";
            public static readonly string DocumentName = "DOCUMENT NAME";
            public static readonly string FileName = "FILE NAME";
            public static readonly string EffectiveDate = "EFFECTIVE DATE";
            public static readonly string LinkedTo = "LINKED TO";
            public static readonly string LastModified = "LAST MODIFIED";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "ui-grid-container")]
        IWebElement gridContainer;

        [FindsBy(How = How.CssSelector, Using = "list-page .title-bar h1")]
        IWebElement pageName;

#pragma warning restore 649
        #endregion

        readonly ILoadableComponent parentPage;

        private string PageName => pageName.Value();

        public UiGrid Grid { get; }

        public DocumentLibrary(IWebDriver driver) : this(driver, null) { }

        public DocumentLibrary(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver, TimeSpan.FromSeconds(15))
        {
            this.parentPage = parentPage;

            Grid = new UiGrid(driver, gridContainer);
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.PathEqual(PATH);
            this.FragmentEqual(FRAGMENT);
            this.ElementDisplayed(gridContainer);
            this.ElementDisplayed(pageName);

            if (DiabloHelper.IsSpinnerDisplayed(driver))
            {
                UnableToLoadMessage = "[DocumentLibrary] Spinner is displayed";
                return false;
            }

            if (PageName != "Document Library")
            {
                UnableToLoadMessage = $"[DocumentLibrary] PageName = '{PageName}'";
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

        public Popover HoverLinkedToColumn(int rowIndex)
        {
            return new WebDriverWait(driver, TimeSpan.FromSeconds(5)).Until(d =>
            {
                Grid.HoverHeader(Column.LinkedTo);
                Grid.Hover(Column.LinkedTo, rowIndex);
                var popovers = Popover.GetPopovers(d);
                if (popovers.Count == 1) return popovers.Single();
                return null;
            });
        }

        public DocumentDetails Open(string code)
        {
            Grid.FilterReset(Column.DocumentCode, new[] { code });
            Grid.ClickRowWhere(Column.DocumentCode, code);
            return new DocumentDetails(driver).Load();
        }

        public DocumentDetails Open(string columnName, string value)
        {
            Grid.ClickRowWhere(columnName, value);
            return new DocumentDetails(driver).Load();
        }

        public void DeleteAllByName(string name)
        {
            Grid.SelectAllWhere(Column.DocumentName, name);
            new DocumentLibraryActions(driver).DeleteSelectedAndConfirm();
        }
    }
}
