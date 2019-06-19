using EM.Tests.UI.Model.Components;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.PageObjects;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.Tests.UI.Model.OldPortal.Documents
{
    public class PortfolioStatementPage : BaseEmPage<PortfolioStatementPage>
    {

        #region Elements
#pragma warning disable 649

        [FindsBy(How = How.CssSelector, Using = "td.RptTtl")]
        IWebElement portfolioReportNameField;

#pragma warning restore 649
        #endregion

        public PortfolioStatementPage(IWebDriver driver, string parentHandle)
             : base(driver, TimeSpan.FromSeconds(30), parentHandle)
        {
        }

        protected override void ExecuteLoad()
        {
            //
        }

        protected override bool EvaluateLoadedStatus()
        {
            this.ElementDisplayed(portfolioReportNameField);

            return true;
        }

        public string ReportName => portfolioReportNameField.Text;

        public IList<IDictionary<string, string>> GetSummaryLines()
        {
            var summaryTitle = driver.FindElement(By.XPath("//td[contains(text(), 'Portfolio Summary of Grants Outstanding as of Ending Date')]"));
            var summaryBody = summaryTitle.FindElement(By.XPath("../.."));
            var summaryColumnHeaders = summaryBody.FindElements(By.XPath("tr[position()=2]/td")).Select(e => e.Text).ToList();
            var numAwards = summaryBody.FindElements(By.XPath("tr")).Count - 3;

            var result = new List<IDictionary<string, string>>();
            for (int awardIndex = 0; awardIndex < numAwards; ++awardIndex)
            {
                var row = new Dictionary<string, string>();
                for (int columnIndex = 0; columnIndex < summaryColumnHeaders.Count; ++columnIndex)
                {
                    var columnName = summaryColumnHeaders[columnIndex];
                    var cellText = summaryBody.FindElement(By.XPath($"tr[position()={awardIndex + 3}]/td[position()={columnIndex + 1}]")).Text;
                    row[columnName] = cellText;
                }
                result.Add(row);
            }

            return result;
        }
    }
}
