using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;

namespace EM.Tests.UI.Model.OldPortal.Documents
{
    public class RestrictedAwardsStatementPage : BaseEmPage<RestrictedAwardsStatementPage>
    {
        #region
#pragma warning disable 649

        [FindsBy(How = How.ClassName, Using = "RptTtl")]
        private IWebElement title;

        [FindsBy(How = How.XPath, Using = "//*[@id='RSTrxnStmtTable']/tbody/tr[2]/td/table/tbody/tr[8]/td")]
        private IWebElement date;

#pragma warning restore 649
        #endregion

        public RestrictedAwardsStatementPage(IWebDriver driver, string currentHandle)
             : base(driver, TimeSpan.FromSeconds(30), currentHandle)
        {
        }

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            if (!title.IsDisplayed())
            {
                UnableToLoadMessage = "[RestrictedAwardsStatementPage] Title not displayed";
                return false;
            }
            return true;
        }

        public string ReportTitle => title.Text;

        public string ReportStartDate => date.Text.Split()[0];

        public string ReportEndDate => date.Text.Split()[2];
    }
}
