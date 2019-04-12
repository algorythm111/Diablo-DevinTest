using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.SharedPages;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using OpenQA.Selenium.Support.UI;
using System;

namespace EM.Tests.UI.Model.Diablo.Settings.Utilities.VestingTemplates
{
    public class VestingTemplatesList : BaseEmPage<VestingTemplatesList>
    {
        private const string PATH = "/em/Settings/Utilities/Index";
        private const string FRAGMENT = "/VestingSchedules";

        public class Column
        {
            public const string Name = "VESTING SCHEDULE TEMPLATE NAME";
            public const string Segments = "SEGMENTS";
            public const string Default = "DEFAULT";
        }

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "list-page[name='Vesting Schedule Template']")]
        private IWebElement listPage;

        [FindsBy(How = How.ClassName, Using = "ui-grid-contents-wrapper")]
        private IWebElement gridContainer;

#pragma warning restore 649
        #endregion

        public UiGrid Grid { get; }

        public VestingTemplatesListActions Actions { get; private set; }

        private readonly ILoadableComponent parentPage;

        public VestingTemplatesList(IWebDriver Driver)
            : this(Driver, null) { }

        public VestingTemplatesList(IWebDriver Driver, ILoadableComponent parentPage)
            : base(Driver, TimeSpan.FromSeconds(30))
        {
            this.parentPage = parentPage;
            Grid = new UiGrid(driver, gridContainer);
            Actions = new VestingTemplatesListActions(Driver);
        }

        protected override bool EvaluateLoadedStatus()
        {
            PathEqual(PATH);
            FragmentEqual(FRAGMENT);
            ElementAttached(listPage);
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
        }

        public VestingTemplateDetails Open(int index = 0)
        {
            Grid.ClickRow(index);
            return new VestingTemplateDetails(driver).Load();
        }

        public VestingTemplatesList SelectByName(string name)
        {
            Grid.SelectWhere(name, Column.Name);
            return this;
        }

        public VestingTemplatesList FilterByName(string name)
        {
            Grid.FilterReset(Column.Name, name);
            return this;
        }

        public VestingTemplatesList FilterBySegments(string name)
        {
            Grid.FilterReset(Column.Segments, name);
            return this;
        }
    }
}
