using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Tests.UI.Model.Diablo.Reports.ReportLaunch
{
    public class ContextMenu : BaseEmPage<ContextMenu>
    {
        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.Id)]
        private IWebElement contextMenu_subMenu_Column_Id_ID;

        [FindsBy(How = How.Id)]
        private IWebElement contextMenu_subMenu_Filter_Id_ID;

        // Column submenu
        [FindsBy(How = How.Id)]
        private IWebElement CALCULATION_ID;

        [FindsBy(How = How.Id)]
        private IWebElement DELETE_COLUMN_ID;

        // Filter submenu
        [FindsBy(How = How.Id)]
        private IWebElement Filter_ID;

#pragma warning restore 649
        #endregion

        public ContextMenu(IWebDriver driver)
            : base(driver, TimeSpan.FromSeconds(15))
        {
        }

        protected override void ExecuteLoad()
        {
            // 
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(contextMenu_subMenu_Column_Id_ID);
            return true;
        }

        public ContextMenu Column()
        {
            contextMenu_subMenu_Column_Id_ID.Click();
            return this;
        }

        public bool FilterDisplayed => contextMenu_subMenu_Filter_Id_ID.IsDisplayed();

        public ContextMenu Filter()
        {
            contextMenu_subMenu_Filter_Id_ID.Click();
            return this;
        }

        public NewComputedColumnModal ColumnNewComputed()
        {
            Column();
            CALCULATION_ID.Click();
            return new NewComputedColumnModal(driver).Load();
        }

        public ConfirmationModal ColumnDelete()
        {
            Column();
            DELETE_COLUMN_ID.Click();
            return new ConfirmationModal(driver);
        }

        public FilterModal FilterFilter()
        {
            Filter();
            Filter_ID.Click();
            return new FilterModal(driver).Load();
        }
    }
}
