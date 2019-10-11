using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class RunWebReport2 : BaseDiabloTempCompanyTest
    {
        [Test]
        [Priority(2)]
        public void ReportFairValueOverride_TC15820()
        {
            var reportsEnum = ReportsEnum.RestrictedStockExpenseAccrualbyAwardType;
            var fairValueOverride = 222;
            var awardDate = DateTime.Today.AddYears(-4);

            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;
            var plan = FixtureEntityBin.Plan.BusinessObject;
            var vestingTemplate = FixtureEntityBin.VestingTemplateCliff.BusinessObject;

            var award = AwardFactory.CreateRSA(equityHolder.Id, plan.Id, vestingTemplate.Id, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var grantDetailsOverrides = new GrantDetailsOverrides(Driver, award.AwardType, award.Id, SecuredPage);
            grantDetailsOverrides.Load();
            grantDetailsOverrides.EnterAwardFairValueAsOfDate(awardDate);
            grantDetailsOverrides.EnterAwardFairValue(fairValueOverride);
            grantDetailsOverrides.AddAwardFairValue();
            GrantDetailsActions.Save();

            var reportPage = ReportsManager.RunStandard(reportsEnum);
            var record = reportPage.Data.AsEnumerable().First(r => r.StringField("Award Number") == award.AwardNumber);
            Assert.That(record.StringField("Award Type"), Is.EqualTo(award.AwardType.GetDescription()));
            Assert.That(record.StringField("Participant ID"), Is.EqualTo(equityHolder.EquityHolderCode));
            Assert.That(record.StringField("Award Number"), Is.EqualTo(award.AwardNumber));
            Assert.That(decimal.Parse(record.StringField("Shares Awarded")), Is.EqualTo(award.SharesGranted));
            Assert.That(decimal.Parse(record.StringField("Fair Value")), Is.EqualTo(fairValueOverride));
        }

        [TestCase(23408, ReportsEnum.RestrictedAwardStatus)] // Bug 36010:UX - UE upon running report when an award is being deleted
        [TestCase(0, ReportsEnum.AccountingEntriesOptionsbyDepartment)] // Bug 36010:UX - UE upon running report when an award is being deleted
        [TestCase(0, ReportsEnum.AccountingEntriesRSbySubsidiary)] // Bug 36010:UX - UE upon running report when an award is being deleted
        [TestCase(0, ReportsEnum.AccountingEntriesRSbyExpGroup)] // Bug 36010:UX - UE upon running report when an award is being deleted
        [Priority(1)]
        public void ReportRunStandard(int TC, ReportsEnum report, bool isSummary = false)
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();
            FixtureEntityBin.RsaRsEvent.BusinessObject.GetType();

            ReportsManager.Load(report).IsSummary.SetSelect(isSummary);
            var launcher = ReportLaunchActions.RunStandard();

            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportCode, Is.EqualTo(report.Code()));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));
            if (launcher.HasReportDateRange)
            {
                Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
                Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            }
            else
            {
                log.Warn($"Report {report} has no Report Date Range");
            }
        }

        [TestCase(30594, ReportsEnum.WarrantsIssuedtoDate)]
        [TestCase(31252, ReportsEnum.RestrictedAwardStatus)]
        [Priority(2)]
        public void ReportShowGrandTotalsLine_TC30594(int TC, ReportsEnum reportsEnum)
        {
            FixtureEntityBin.RsuRsEvent.BusinessObject.GetType();
            FixtureEntityBin.Warrant.BusinessObject.GetType();

            var report = ReportsManager.RunStandard(reportsEnum);
            Assert.That(report.Contains("Grand Totals"), "Contains 'Grand Totals'");
        }

        [TestCase(16891, ReportsEnum.OptionsOutstanding, true)]
        [TestCase(16891, ReportsEnum.OptionsOutstanding, false)]
        public void ReportRunWebOptionsOutstanding(int TC, ReportsEnum report, bool isSummary)
        {
            var award = AwardFactory.CreateNQSO(
                FixtureEntityBin.EquityHolder.BusinessObject.Id,
                FixtureEntityBin.Plan.BusinessObject.Id,
                FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id,
                DateTime.Today.AddYears(-4));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ReportsManager.Load(report).IsSummary.SetSelect(isSummary);
            var launcher = ReportLaunchActions.RunStandard();

            Assert.That(launcher.CompanyName, Is.EqualTo(CompanyName));
            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportCode, Is.EqualTo(report.Code()));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.HasReportDateRange);
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.Contains(FixtureEntityBin.Plan.BusinessObject.PlanName + " Total"));
        }

        [Test]
        public void ReportCommonEquivalentsCapitalizationOnlyDetail_TC45289()
        {
            var sharesToGrant = 255;
            var sharesToRepurchase = 30;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateCliff.Id, DateTime.Today.AddMonths(-1));
            award.SharesGranted = sharesToGrant;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            ApiClient.SubmitNewExercise(exerciseSubmission);

            var filters = new Dictionary<string, List<string>> { { "registeredOwner.equityHolderCode", new List<string> { equityHolder.EquityHolderCode } } };
            var securityTransactionId = ApiClient.GetSecurityTransactions(filters).Single().Id;
            var repurchase = TransactionFactory.CreateRepurchase(securityTransactionId, exerciseSubmission.ExerciseDate.Value.AddDays(10), sharesToRepurchase, 25);
            ApiClient.RepurchaseSecurityTransaction(repurchase);

            var launchPage = ReportsManager.Load(ReportsEnum.CommonEquivalentsCapitalizationOnlyDetail);
            var report = launchPage.Actions.RunStandard();
            var shares = report.Data
                .FindRows("Equityholder ID", equityHolder.EquityHolderCode)
                .Single(r => r.StringField("Line Item") == "Ending Outstanding"
                           && r.StringField("Type") == "Exercises Repurchased")
                .DecimalField("Shares");
            Assert.That(shares, Is.EqualTo(-sharesToRepurchase));
        }

        [Test]
        public void ReportCommonEquivalentsCapitalizationOnlyDetail_TC45316()
        {
            var sharesToIssue = 500;
            //var sharesToRepurchase = 35;
            var issueDate = DateTime.Today.AddMonths(-4);
            //var repurchaseDate = DateTime.Today.AddMonths(-2);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var securityTransaction = TransactionFactory.CreateSecurityTransaction(equityHolder, FixtureEntityBin.Security.BusinessObject);
            securityTransaction.SharesIssued = sharesToIssue;
            securityTransaction.IssueDate = issueDate;
            securityTransaction.Id = TestTemporaryEntities.CreateSecurityTransactions(securityTransaction);

            //var repurchase = TransactionFactory.CreateRepurchase(securityTransaction.Id, repurchaseDate, sharesToRepurchase, 25);
            //ApiClient.RepurchaseSecurityTransaction(repurchase);

            var launchPage = ReportsManager.Load(ReportsEnum.CommonEquivalentsCapitalizationOnlyDetail);
            var report = launchPage.Actions.RunStandard();
            var rows = report.Data.FindRows("Equityholder ID", equityHolder.EquityHolderCode);
            var endingOutstanding = rows.Single(r =>
                    r.StringField("Line Item") == "Ending Outstanding"
                    && r.StringField("Type") == "Issued Shares")
                .DecimalField("Shares");

            Assert.That(endingOutstanding, Is.EqualTo(sharesToIssue));

            var launchPageSummary = ReportsManager.Load(ReportsEnum.CommonEquivalentsCapitalizationOnly);
            var reportSummary = launchPageSummary.Actions.RunStandard();
            var newIssues = reportSummary.Data.FindRow(r => r.StringField(0) == "Common Shares - New Issues from Authorized").DecimalField("Actual Outstanding");
            var totalWeightedDilutiveShares = reportSummary.Data.FindRow(r => r.StringField(0) == "Total Weighted Dilutive Shares").DecimalField("Actual Outstanding");

            Assert.That(newIssues, Is.EqualTo(sharesToIssue));
            Assert.That(totalWeightedDilutiveShares, Is.EqualTo(sharesToIssue));
        }
    }
}
