using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.Portal.Documents
{
    public class HoldingsStatementPage : BaseEmPage<HoldingsStatementPage>
    {
        const string PATH = "/sys/reports/report_page.aspx";

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "#MagicServerDiv div.card-body.text-center")]
        IWebElement noDataElement;

        [FindsBy(How = How.ClassName)]
        IWebElement RptTtl;

        [FindsBy(How = How.CssSelector, Using = "td.RptTtl")]
        IList<IWebElement> reportTitles;

#pragma warning restore 649
        #endregion

        public HoldingsStatementPage(IWebDriver driver, string currentHandle)
             : base(driver, TimeSpan.FromSeconds(30), currentHandle)
        {
        }

        List<IWebElement> titles { get { return reportTitles.ToList(); } }

        public IWebElement ReportTitle
        {
            get
            {
                titles[1].WaitDisplayed(5);
                return titles[1];
            }
        }

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            // this.PathEqual(driver, PATH);

            if (!reportTitles.Any() && !noDataElement.IsDisplayed())
            {
                UnableToLoadMessage = "!reportTitles.Any() && !noDataElement.IsDisplayed()";
                return false;
            }

            return true;
        }

        public string ReportTitle1 => RptTtl.Value();
    }
}
