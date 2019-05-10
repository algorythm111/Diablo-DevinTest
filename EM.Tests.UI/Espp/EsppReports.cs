using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Data;
using System.IO;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Configuration;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Espp
{
    [Category(TestCategory.BamlAndNonBaml)]
    public class EsppReports : BaseDiabloTest
    {
        public EsppReports()
            : base(LoginRole.ESPPPlanAdmin, true)
        {
        }

        [TestCase(28775, ReportsEnum.EquityHolderContributions)]
        [TestCase(28776, ReportsEnum.ParticipantTransactions)]
        [TestCase(35296, ReportsEnum.NameAndAddress)]
        [Priority(1)]
        public void EsppRunReport(int TC, ReportsEnum reportsEnum)
        {
            var report = ReportsManager.RunStandard(reportsEnum);
            Assert.Multiple(() =>
            {
                Assert.That(report.ReportCode, Is.EqualTo(reportsEnum.Code()));
                Assert.That(report.ReportName, Is.EqualTo(reportsEnum.Name()));
                Assert.That(report.CompanyName, Is.EqualTo(CompanyName));
                Assert.That(report.TitleParametersAsString, Is.Not.Empty);
            });
        }

        [ExcludeBrowser(Browser.Firefox)]
        [TestCase(35296, ReportsEnum.NameAndAddress, ReportResponseFormat.Csv)]
        [TestCase(35296, ReportsEnum.NameAndAddress, ReportResponseFormat.Txt)]
        [TestCase(37181, ReportsEnum.EquityHolderContributions, ReportResponseFormat.Csv)]
        public void EsppReportDownload(int TC, ReportsEnum reportsEnum, ReportResponseFormat reportResponseFormat)
        {
            var dsv = ReportsManager.RunDsv(reportsEnum, reportResponseFormat);
            Assert.That(Path.GetFileNameWithoutExtension(dsv.FileName), Is.EqualTo(Path.GetFileNameWithoutExtension(reportsEnum.FileName())));
        }

        [TestCase(35296, ReportsEnum.NameAndAddress)]
        public void EsppReportRunHandsFree(int TC, ReportsEnum reportsEnum)
        {
            if (EnvironmentManager.Instance.IsBaml)
                Assume.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");
            else
                Assert.That(Db.GetActiveServices(EnvironmentManager.Instance.TestingEnvironment.DefaultSchema), Does.Contain("BRS1").Or.Contain("BRS2").Or.Contain("BRS3").Or.Contain("BRS4"), "Batch Reporting Service is not running");

            var job = EsppApiClient.GetBatchJob(() => ReportsManager.RunHandsFree(reportsEnum, false, false, ""), TimeSpan.FromSeconds(10), reportsEnum.Title(), Username);
            EsppTestTemporaryEntities.QueueDisposal(c => c.DeleteBatchReportJob(job.JobId));
            job = EsppApiClient.WaitBatchJobStatus(job, "C", TimeSpan.FromMinutes(10));
        }

        [TestCase(ReportsEnum.EquityHolderContributions, ExpectedResult = 1)]
        [TestCase(ReportsEnum.ParticipantTransactions, ExpectedResult = 1)]
        [TestCase(ReportsEnum.EsppExpenseAccrualByTaxEntity, ExpectedResult = 1)]
        [TestCase(ReportsEnum.EsppPurchasesInformationStatement, ExpectedResult = 1)]
        [TestCase(ReportsEnum.ShareIssuanceRequestEspp, ExpectedResult = 1)]
        [TestCase(ReportsEnum.IrsReportingForm3922423EsppTransfers, ExpectedResult = 1)]
        [TestCase(ReportsEnum.NameAndAddress, ExpectedResult = 1)]

        [TestCase(ReportsEnum.ParticipantSummary, ExpectedResult = 0)]
        [TestCase(ReportsEnum.AwardDetail, ExpectedResult = 0)]
        [TestCase(ReportsEnum.SecurityTransactionList, ExpectedResult = 0)]
        [Priority(1)]
        public int EsppReports_TC29080(ReportsEnum reportsEnum)
        {
            var reportTitle = reportsEnum.Name();

            ReportsList.Load();
            ReportsList.FilterByTitle(reportTitle);
            var col = ReportsList.Grid.GetColumn(ReportsList.Column.ReportTitle.GetDescription());

            return col.Count(x => x == reportTitle);
        }

        [Test]
        [Priority(1)]
        public void EsppReportsForms3922BCD_TC29082()
        {
            var expectedForms = new[]
            {
                "Employee Form 3922 B - Employee",
                "Employee Form 3922 C - Corporation",
                "Employee Form 3922 D - Transferor"
            };

            ReportsList.Load();
            var launchForm = ReportsList.OpenForm("Employee Form 3922");
            Assert.That(launchForm.Froms, Is.EquivalentTo(expectedForms));
        }

        [Test]
        [Priority(2)]
        public void PurchasePeriodAndReservesReport_TC33685()
        {
            var contributionAmount = 150;
            var purchasePrice = 5;
            var purchasedShares = contributionAmount / purchasePrice;

            var plan = EsppFactory.CreateEsppPlan(FixtureEntityBin.Security.BusinessObject.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.BeginDate = DateTime.Today.AddMonths(-12);
            offeringPeriod.EndDate = DateTime.Today.AddMonths(-6);
            offeringPeriod.PurchasePeriodDuration = 6;
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppTestTemporaryEntities.ApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).First();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, FixtureEntityBin.EquityHolder.BusinessObject, purchasePeriod.BeginDate.Value);
            contribution.Amount = contributionAmount;
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriod.PurchasePeriodId,
                purchasePeriod.PurchaseDate.Value, purchasePrice, false);

            using (var report = ReportsManager.RunCsv(ReportsEnum.PurchasePeriodAndReservesReport))
            {
                var rows = report.AsEnumerable().Where(r => r.StringField("ESPPPLANNAME") == plan.PlanName).ToList();
                var initialReserveShares = plan.PlanReserves.Single().ReserveShares;
                Assert.Multiple(() =>
                {
                    Assert.That(rows, Has.Exactly(2).Items);
                    Assert.That(rows[0].StringField("DESCRIPTION"), Is.EqualTo("Initial Shares Reserved"));
                    Assert.That(rows[0].DecimalField("NOSHARES"), Is.EqualTo(initialReserveShares));
                    Assert.That(rows[0].DecimalField("RESERVESHARES"), Is.EqualTo(initialReserveShares));
                    Assert.That(rows[1].StringField("DESCRIPTION"), Is.EqualTo("Purchase"));
                    Assert.That(rows[1].DecimalField("NOSHARES"), Is.EqualTo(-purchasedShares));
                    Assert.That(rows[1].DecimalField("RESERVESHARES"), Is.EqualTo(initialReserveShares - purchasedShares));
                });
            }
        }
    }
}
