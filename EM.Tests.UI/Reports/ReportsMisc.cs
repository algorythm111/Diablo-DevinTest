using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Entities.Reports;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class ReportsMisc : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void PortfolioStatementReportCancellations_TC31079()
        {
            var cancelledShares = 25;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.TwoYear50, DateTime.Today.AddMonths(-18));
            award.SharesGranted = 100;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var awardCancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var newCancellationPage = awardCancellationsPage.NewCancellation();
            newCancellationPage.EnterCancellationDate(DateTime.Today);
            newCancellationPage.Items.Last().EnterCancel(cancelledShares);
            newCancellationPage.CancellationActions.ProcessCancellations();

            var nameAddressReport = ReportsManager.Load(ReportsEnum.PortfolioStatement);
            nameAddressReport.SelectReportType(ReportResponseFormat.Html);
            nameAddressReport.AddParticipantToFilter(equityHolder.LastName);
            var report = ReportLaunchActions.RunStandard();

            var awardRows = GetPortfolioStatementReportAwardRows(Driver);
            Assert.That(awardRows, Has.Exactly(1).Items);
            Assert.That(awardRows.Single()["Grant Number"], Is.EqualTo(award.AwardNumber));
            Assert.That(DiabloHelper.ParseDate(awardRows.Single()["Grant Date"]), Is.EqualTo(award.GrantDate));
            Assert.That(decimal.Parse(awardRows.Single()["Cancelled"]), Is.EqualTo(cancelledShares));
        }

        [Test]
        [Priority(2)]
        public void StockLedgerReport_TC30554()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.TwoYear50, DateTime.Today.AddMonths(-18));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndTypeAndStatus(equityHolder.EquityHolderCode, IssueType.RestrictedStock, IssueStatus.Active);
            var certificateNumber = SecurityTransactionsList.Grid.GetColumn(SecurityTransactionsList.Column.CertificateNumber).Single();

            var launchPage = ReportsManager.Load(ReportsEnum.StockLedger);
            var report = ReportLaunchActions.RunStandard();

            var certificateNumbers = report.Data.AsEnumerable().Select(r => r.StringField("Certificate Number"));
            Assert.That(certificateNumbers, Does.Contain(certificateNumber));

            SecurityTransactionsList.Load();
            SecurityTransactionsList.FilterByParticipantAndTypeAndStatus(equityHolder.EquityHolderCode, IssueType.RestrictedStock, IssueStatus.Active);
            SecurityTransactionsList.Grid.SelectRow(0);
            SecurityTransactionsListActions.DeleteSelectedAndConfirm();

            launchPage = ReportsManager.Load(ReportsEnum.StockLedger);
            report = ReportLaunchActions.RunStandard();

            certificateNumbers = report.Data.AsEnumerable().Select(r => r.StringField("Certificate Number"));
            Assert.That(certificateNumbers, Is.Not.Empty);
            Assert.That(certificateNumbers, Does.Not.Contain(certificateNumber));
        }

        private IList<IDictionary<string, string>> GetPortfolioStatementReportAwardRows(IWebDriver driver)
        {
            var title = driver.FindElements(By.CssSelector(".header1")).Single(e => e.Text == "Restricted-Based Awards");
            var table = title.FindElement(By.XPath("./following-sibling::*[2]"));
            var tableHeaders = table.FindElement(By.TagName("thead")).FindElements(By.XPath("./tr/th")).Select(e => e.Text).ToList();
            var tableRows = table.FindElement(By.TagName("tbody")).FindElements(By.XPath("./tr"));

            var result = new List<IDictionary<string, string>>();
            foreach (var tableRow in tableRows)
            {
                var row = new Dictionary<string, string>();
                for (int columnIndex = 0; columnIndex < tableHeaders.Count; ++columnIndex)
                {
                    var columnName = tableHeaders[columnIndex];
                    var cellText = tableRow.FindElement(By.XPath($"./td[position()={columnIndex + 1}]")).Text;
                    row[columnName] = cellText;
                }
                result.Add(row);
            }
            return result;
        }

        [Test]
        [Priority(2)]
        public void ReportTitleMatchesReportName_TC37769()
        {
            //var reports = Db.Database.EMS_REPORTS
            //    .Where(x => x.REPORTTITLE != x.REPORTNAME && !x.REPORTCODE.StartsWith("USER") && !x.EMS_REPORT_COMPANY.Any()).ToList();
            //Assume.That(reports.Select(x => x.REPORTTITLE), Is.Empty);

            var sql = "select * from EMS_REPORT r where r.REPORTTITLE <> r.REPORTNAME and r.REPORTCODE not like 'USER%' and r.COMPANYID = 0";
            var reports = Db.Database.Database.SqlQuery(typeof(EMS_REPORT), sql).ToListAsync().Result;
            Assume.That(reports, Is.Empty);
        }
    }
}
