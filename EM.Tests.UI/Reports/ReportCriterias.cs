using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class ReportCriterias : BaseDiabloTest
    {
        [Priority(2)]
        [TestCase(16916, ReportsEnum.OptionForfeitures)]
        public void ReportCriteriaSaveWithRunAsSummary(int TC, ReportsEnum report)
        {
            var criteriaName = GetNextName().ToLower();
            var page = ReportsManager.Load(report);
            page.IsSummary.Select();
            page.EnterCriteriaName(criteriaName);
            page.SaveReportParameters();
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, report.Code()));

            page.Reload();
            page.SelectCriteriaId(criteriaName);
            Assert.That(page.IsSummary.Selected);
            var launcher = ReportLaunchActions.RunStandard();
        }

        [Priority(2)]
        [TestCase(ReportsEnum.AwardDetail)]
        public void ReportCriteriaDateRange_TC16926(ReportsEnum reportsEnum)
        {
            var criteriaName = GetNextName().ToLower();
            var periodType = PeriodType.Yearly;
            var fromDate = new DateTime(2015, 8, 1);
            var toDate = new DateTime(2015, 8, 31);

            var page = ReportsManager.Load(reportsEnum);
            page.EnterReportFromDate(fromDate);
            page.EnterReportToDate(toDate);
            page.SelectPeriod(periodType);
            page.SelectGrantType("-- All --");
            page.EnterCriteriaName(criteriaName);
            page.SaveReportParameters();

            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, reportsEnum.Code()));

            page.Reload();
            Assert.That(page.Criterias, Does.Contain(criteriaName));

            page.SelectCriteriaId(criteriaName);
            Assert.That(page.ReportDateRangeFrom, Is.EqualTo(fromDate));
            Assert.That(page.ReportDateRangeTo, Is.EqualTo(toDate));
            Assert.That(page.ReportPeriodType, Is.EqualTo(periodType));
        }

        [TestCase(ReportsEnum.AccountOpeningImportTemplate)]
        [Priority(2)]
        public void ReportCriteriaChangeParams_TC16971(ReportsEnum reportsEnum)
        {
            string criteriaName = GetNextName().ToLower();

            var detailsPage = ReportsManager.Load(reportsEnum);
            detailsPage.SelectPeriod(PeriodType.Quarterly);
            detailsPage.IsSummary.Select();
            detailsPage.EnterCriteriaName(criteriaName);
            detailsPage.SaveReportParameters();

            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, reportsEnum.Code()));

            detailsPage.Reload();
            detailsPage.SelectCriteriaId(criteriaName);
            detailsPage.SelectPeriod(PeriodType.ExactDates);
            detailsPage.IsSummary.Deselect();
            detailsPage.SaveReportParameters();

            detailsPage.Reload();
            detailsPage.SelectCriteriaId(criteriaName);
            Assert.That(detailsPage.IsSummary.Selected, Is.False);
            Assert.That(detailsPage.ReportPeriodType, Is.EqualTo(PeriodType.ExactDates));
        }

        [Priority(2)]
        [TestCase(18213, ReportsEnum.AwardDetail, "PSS")]
        [TestCase(18232, ReportsEnum.RSCancellationReport, null)]
        [TestCase(18233, ReportsEnum.RSConfirmationofRelease, "PSS-M")]
        public void ReportCriteriaSaveWithAwardTypeThenRun(int tc, ReportsEnum report, string awardType)
        {
            var criteriaName = GetNextName().ToLower();

            var page = ReportsManager.Load(report);
            if (awardType != null)
                page.SelectGrantType(awardType);
            page.EnterCriteriaName(criteriaName);
            page.SaveReportParameters();
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, report.Code()));

            page.Reload();
            page.SelectCriteriaId(criteriaName);

            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Today));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Today));
        }

        [TestCase(16916, ReportsEnum.OptionForfeitures)]
        [TestCase(18266, ReportsEnum.AccountOpeningImportTemplate)]
        [Priority(2)]
        public void ReportCriteriaRun(int TC, ReportsEnum reportsEnum)
        {
            var code = reportsEnum.Code();
            var criteriaName = GetNextName().ToLower();

            ApiClient.SaveCriteria(code, criteriaName, new ReportFilterGraph() { ReportCode = code });
            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, code));

            var page = ReportsManager.Load(reportsEnum);
            page.SelectCriteriaId(criteriaName);
            var launcher = page.Actions.RunStandard();
            Assert.That(launcher.ReportCode, Is.EqualTo(code));
        }

        [TestCase(ReportsEnum.RestrictedAwardStatus)]
        [Priority(2)]
        public void ReportCriteriaUpdate_TC18450(ReportsEnum reportsEnum)
        {
            var criteriaName = GetNextName().ToLower();
            var reportResponseFormat = ReportResponseFormat.Html;
            var reportResponseFormat2 = ReportResponseFormat.Csv;
            var fromDate = new DateTime(2011, 1, 1);
            var fromDate2 = new DateTime(2012, 2, 2);
            var toDate = new DateTime(2015, 5, 5);
            var toDate2 = new DateTime(2016, 6, 6);
            var reportPeriodType = PeriodType.ExactDates;
            var reportPeriodType2 = PeriodType.Monthly;

            var page = ReportsManager.Load(reportsEnum);
            page.SelectReportType(reportResponseFormat);
            page.EnterReportFromDate(fromDate);
            page.EnterReportToDate(toDate);
            page.SelectPeriod(reportPeriodType);
            page.EnterCriteriaName(criteriaName);
            page.SaveReportParameters();

            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, reportsEnum.Code()));

            page.Reload();
            page.SelectCriteriaId(criteriaName);
            Assert.That(page.ReportTypeAsEnum, Is.EqualTo(reportResponseFormat));
            Assert.That(page.ReportDateRangeFrom, Is.EqualTo(fromDate));
            Assert.That(page.ReportDateRangeTo, Is.EqualTo(toDate));
            Assert.That(page.ReportPeriodType, Is.EqualTo(reportPeriodType));

            page.SelectReportType(reportResponseFormat2);
            page.EnterReportFromDate(fromDate2);
            page.EnterReportToDate(toDate2);
            page.SelectPeriod(reportPeriodType2);
            page.SaveReportParameters();

            page.Reload();
            page.SelectCriteriaId(criteriaName);
            Assert.That(page.ReportTypeAsEnum, Is.EqualTo(reportResponseFormat2));
            Assert.That(page.ReportDateRangeFrom, Is.EqualTo(fromDate2));
            Assert.That(page.ReportDateRangeTo, Is.EqualTo(toDate2));
            Assert.That(page.ReportPeriodType, Is.EqualTo(reportPeriodType2));
        }

        [TestCase(ReportsEnum.RestrictedAwardStatus, "Daily", "Insiders")]
        [Priority(2)]
        public void ReportCategorizationSaveNew_TC18451(ReportsEnum reportsEnum, string frequency, string audience)
        {
            var page = ReportsManager.Load(reportsEnum);
            var alert = page.SaveCategorization(false, frequency, audience);
            Assert.That(alert.MessageText, Does.Contain("Categorization saved successfully..."));
            TestTemporaryEntities.QueueDisposal(c => c.UpdateCategorizationOptions(reportsEnum.Code(), new ReportOptions()));
            page.Reload();
            Assert.That(page.Frequencies.Load().SelectedOptions, Has.One.Items.And.One.EqualTo(frequency));
            Assert.That(page.Audiences.Load().SelectedOptions, Has.One.Items.And.One.EqualTo(audience));
        }

        [TestCase(ReportsEnum.RestrictedAwardStatus)]
        [Priority(2)]
        public void ReportCategorizationUpdate_TC18452(ReportsEnum reportsEnum)
        {
            string reportCode = reportsEnum.Code();

            ReportOptions categorizationOptions = ApiClient.GetCategorizationOptions();
            ReportFrequency frequency = categorizationOptions.Frequencies.First();
            ReportAudience audience = categorizationOptions.Audiences.First();
            string frequency2 = categorizationOptions.Frequencies.Skip(1).First().Frequency;
            string audience2 = categorizationOptions.Audiences.Skip(1).First().Audience;

            var reportOptions = new ReportOptions();
            reportOptions.Audiences.Add(audience);
            reportOptions.Frequencies.Add(frequency);
            TestTemporaryEntities.UpdateCategorizationOptions(reportCode, reportOptions, new ReportOptions());

            var page = ReportsManager.Load(reportsEnum);
            var alert = page.SaveCategorization(false, frequency2, audience2);
            Assert.That(alert.MessageText, Does.Contain("Categorization saved successfully..."));
            page.Reload();
            Assert.That(page.Frequencies.Load().SelectedOptions, Has.One.Items.And.One.EqualTo(frequency2));
            Assert.That(page.Audiences.Load().SelectedOptions, Has.One.Items.And.One.EqualTo(audience2));
        }
    }
}
