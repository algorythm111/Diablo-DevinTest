using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Settings.EsppLookups;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;

namespace EM.Tests.UI.Model.Diablo.Settings.DashboardEditor
{
    public class DashboardEditorMessagesEditor : BaseEmPage<DashboardEditorMessagesEditor>
    {
        private const string PATH = "/em/Settings/DashboardEditor/Index";
        private const string FRAGMENT = "/Messages";

        #region Elements
#pragma warning disable 649, 169

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement uiGridContainer;

#pragma warning restore 649, 169
        #endregion

        private ILoadableComponent parentPage;

        public UiGrid Grid { get; }
        public DashboardEditorMessagesEditorActions Actions { get; }
        public IList<Row> Rows => Grid.GetRows((h, e) => new Row(h, e));
        public DashboardEditorTabBar TabBar => new DashboardEditorTabBar(driver);

        public DashboardEditorMessagesEditor(IWebDriver driver) : this(driver, null) { }

        public DashboardEditorMessagesEditor(IWebDriver driver, ILoadableComponent parentPage)
            : base(driver)
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, uiGridContainer);
            Actions = new DashboardEditorMessagesEditorActions(driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementDisplayed(uiGridContainer);
            EnsureSpinnerInactive();
            return true;
        }

        protected override void ExecuteLoad()
        {
            if (parentPage != null)
            {
                parentPage.Load();
                driver.Open(PATH);
            }
        }

        public static class Column
        {
            public static readonly string RoleName = "ROLE NAME";
            public static readonly string MessageTitle = "MESSAGE TITLE";
            public static readonly string Message = "MESSAGE";
            public static readonly string Widget = "WIDGET";
            public static readonly string FirstDisplayDate = "FIRST DISPLAY DATE";
            public static readonly string LastDisplayDate = "LAST DISPLAY DATE";
        }

        public class Row : UiGrid.UiGridRow
        {
            public string RoleName => Cell("ROLE NAME").AsString;
            public string MessageTitle => Cell("MESSAGE TITLE").AsString;
            public string Message => Cell("MESSAGE").AsString;
            public string Widget => Cell("WIDGET").AsString;
            public DateTime? FirstDisplayDate => Cell("FIRST DISPLAY DATE").AsDate;
            public DateTime? LastDisplayDate => Cell("LAST DISPLAY DATE").AsDate;

            public Row(IEnumerable<string> headers, IWebElement element)
                : base(headers, element) { }
        }
    }
}
