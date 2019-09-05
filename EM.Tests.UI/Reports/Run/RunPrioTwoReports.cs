using EM.BusinessLogic.Awards.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using EM.Tests.Core;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    [Priority(2)]
    public class RunPrioTwoReports : BaseDiabloTest
    {
        private void StandardVerifications(ReportsLauncher launcher, ReportsEnum reportName)
        {
            Assert.That(launcher.ReportName, Is.EqualTo(reportName.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
        }

        [Priority(2)]
        [TestCase(16906, ReportsEnum.RestrictedStockFutureVesting)] // Rest Stock Future Vest Specific Dates
        [TestCase(16913, ReportsEnum.NameAndAddress)] // Name and Add Tab Specific Dates
        [TestCase(16961, ReportsEnum.OptionFutureVestingReport)] // Future Vesting Active Form 1099
        public void ReportRunWeb(int TC, ReportsEnum report)
        {
            var page = ReportsManager.Load(report);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
        }

        [Priority(2)]
        [TestCase(16885, ReportsEnum.DisclosureRSAwardSummary)]
        [TestCase(16890, ReportsEnum.OptionSARExercises)]
        [TestCase(16895, ReportsEnum.OptionsOutstanding)]
        [TestCase(16900, ReportsEnum.OptionsOutstandingByDepartment)]
        [TestCase(16912, ReportsEnum.NameAndAddress)]
        [TestCase(16920, ReportsEnum.DeferredTaxOptionsExpirationbyAward)]
        [TestCase(16937, ReportsEnum.OptionFutureVestingReport)]
        [TestCase(16946, ReportsEnum.RSCancellationReport)]
        public void ReportRunWebWithSpecificReportDates(int TC, ReportsEnum report)
        {
            var from = DateTime.Today.AddYears(-2);
            var to = DateTime.Today.AddDays(-2);

            var page = ReportsManager.Load(report);
            page.EnterReportFromDate(from);
            page.EnterReportToDate(to);
            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(@from));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(to));
            Assert.True(DateTime.Now - launcher.ReportRunDateAsDateTime < TimeSpan.FromDays(1));
        }

        [Priority(2)]
        [TestCase(16901, ReportsEnum.AllAwardsExpenseAccrualbySubsidiary, true)]
        [TestCase(16904, ReportsEnum.RestrictedStockFutureVesting, false)]
        [TestCase(16907, ReportsEnum.RestrictedStockFutureVesting, true)]
        [TestCase(16908, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType, true)]
        [TestCase(16911, ReportsEnum.NameAndAddress, true/*, Ignore = "Bug 30993:UX - Some reports won’t run as summary only"*/)]
        [TestCase(16918, ReportsEnum.OptionForfeitures, false)]
        [TestCase(16922, ReportsEnum.DeferredTaxOptionsExpirationbyAward, false)]
        [TestCase(16928, ReportsEnum.RestrictedStockDailyTransactionRecap, false)]
        public void ReportRunWebAsQuarterly(int TC, ReportsEnum report, bool runAsSummary)
        {
            var from = DateTime.Today.AddYears(-2);
            var to = DateTime.Today.AddDays(-2);

            var page = ReportsManager.Load(report);
            page.SelectPeriod(PeriodType.Quarterly);
            page.IsSummary.SetSelect(runAsSummary);
            page.EnterReportFromDate(from);
            page.EnterReportToDate(to);

            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (LoadableComponentException)
            {
                if (report == ReportsEnum.NameAndAddress)
                {
                    Assert.Inconclusive("Bug 30993:UX - Some reports won’t run as summary only");
                }
                throw;
            }

            Assert.That(launcher.ReportName, Is.EqualTo(report.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(@from));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(to));
            Assert.True(DateTime.Now - launcher.ReportRunDateAsDateTime < TimeSpan.FromDays(1));
        }

        [Priority(2)]
        [TestCase(16902, ReportsEnum.AllAwardsExpenseAccrualbySubsidiary, false)]
        [TestCase(16905, ReportsEnum.RestrictedStockFutureVesting, false)]
        [TestCase(16909, ReportsEnum.RestrictedStockExpenseAccrualbyAwardType, true)]
        [TestCase(16921, ReportsEnum.DeferredTaxOptionsExpirationbyAward, true)]
        [TestCase(16938, ReportsEnum.OptionFutureVestingReport, false)]
        public void ReportRunWebWithAwardDates(int tc, ReportsEnum report, bool runAsSummary)
        {
            var from = DateTime.Now.AddYears(-2);
            var to = DateTime.Now.AddYears(2);

            var page = ReportsManager.Load(report);
            page.EnterAwardFromDate(from);
            page.EnterAwardToDate(to);
            page.IsSummary.SetSelect(runAsSummary);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            Assert.That(launcher.TitleParametersAsString, Does.Contain(DateTime.Now.AddYears(-2).ToString("%d")));
            Assert.That(launcher.TitleParametersAsString, Does.Contain(DateTime.Now.AddYears(2).ToString("%d")));
        }

        [Priority(2)]
        [TestCase(16919, ReportsEnum.OptionForfeitures, "Director")]
        [TestCase(16930, ReportsEnum.RestrictedStockDailyTransactionRecap, "Director")]
        [TestCase(16945, ReportsEnum.RSCancellationReport, "Director")]
        [TestCase(16955, ReportsEnum.StockOptionDailyTransactionRecap, "Director")]
        public void ReportRunWebWithParticipantEmploymentInfo(int TC, ReportsEnum report, string employmentInfo)
        {
            var page = ReportsManager.Load(report);
            page.SelectParticipantEmploymentInfo(employmentInfo);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            Assert.That(launcher.TitleParametersAsString, Does.Contain($"GranteeType={employmentInfo}"));
        }


        [Priority(2)]
        // [ActiveBug("Bug 29522:UX - Report 'Award Detail' throw error when run standard")]
        [TestCase(16925, ReportsEnum.AwardDetail)]
        public void ReportRunWebWithGrantNumberFilter(int TC, ReportsEnum report)
        {
            var page = ReportsManager.Load(report);
            page.AddGrantNumberToFilter("10");
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
        }


        [Priority(2)]
        [TestCase(16932, ReportsEnum.RestrictedStockDailyTransactionRecap)]
        [TestCase(16954, ReportsEnum.StockOptionDailyTransactionRecap)]
        public void ReportRunWebWithParticipantFilter(int TC, ReportsEnum report)
        {
            var name = ApiClient.GetEquityHolder(TestData.EquityHolderId.Mann).LastName;
            var page = ReportsManager.Load(report);
            page.AddParticipantToFilter(name);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            Assert.That(launcher.TitleParametersAsString, Does.Contain(name));
        }


        [Priority(2)]
        [TestCase(16884, ReportsEnum.DisclosureRSAwardSummary, AwardType.RSA)]
        [TestCase(16889, ReportsEnum.OptionSARExercises, AwardType.PNQ)]
        [TestCase(16894, ReportsEnum.OptionsOutstanding, AwardType.PNQ)]
        [TestCase(16924, ReportsEnum.AwardDetail, AwardType.PSS)] // It is possible, that tests wll be failed - because report can generate for a long time
        [TestCase(16931, ReportsEnum.RestrictedStockDailyTransactionRecap, AwardType.PSS)]
        public void ReportRunWebWithGrantType(int TC, ReportsEnum report, AwardType awardType)
        {
            var page = ReportsManager.Load(report);
            page.SelectGrantType(awardType);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            Assert.That(launcher.TitleParametersAsString, Does.Contain($"AwardType={awardType.GetDescription()}"));
        }

        [Priority(2)]
        [TestCase(16933, ReportsEnum.DisclosureOptionSummary, "Exclude Awards when FV = 0", true, AccStandard.FAS)]
        [TestCase(16934, ReportsEnum.DisclosureOptionSummary, "Include Awards when FV = 0", false, AccStandard.IFRS)]
        [TestCase(16935, ReportsEnum.DisclosureOptionSummary, "Include Awards when FV = 0", false, AccStandard.FAS)]
        [TestCase(16950, ReportsEnum.DisclosureOptionDetail, "Exclude Awards when FV = 0", true, AccStandard.FAS)]
        [TestCase(16951, ReportsEnum.DisclosureOptionDetail, "Include Awards when FV = 0", false, AccStandard.IFRS)]
        [TestCase(16952, ReportsEnum.DisclosureOptionDetail, "Include Awards when FV = 0", false, AccStandard.FAS)]
        public void ReportRunDisclosureOption(int TC, ReportsEnum report, string fairValue, bool hideNoActivity, AccStandard accStandard)
        {
            var page = ReportsManager.Load(report);
            page.AddReportFilter(ReportFilterFactory.FairValue(fairValue));
            page.HideNoActivityChbx.SetSelect(hideNoActivity);
            page.SelectAccountingStandard(accStandard);

            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (UnexpectedErrorException)
            {
                if (report == ReportsEnum.DisclosureOptionSummary)
                {
                    Assert.Inconclusive("Bug 36684: Disclosure - Option Summary report fails with Unexpected Error when there is a grant with fractional shares");
                }

                throw;
            }

            Assert.That(launcher.ReportName, Contains.Substring(report.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
        }

        [Priority(2)]
        [TestCase(16947, ReportsEnum.DisclosureRSAwardsDetail, true, AccStandard.FAS)]
        [TestCase(16948, ReportsEnum.DisclosureRSAwardsDetail, false, AccStandard.IFRS)]
        [TestCase(16949, ReportsEnum.DisclosureRSAwardsDetail, false, AccStandard.FAS)]
        public void ReportRunDisclosureRSAwardsDetail(int TC, ReportsEnum report, bool hideNoActivity, AccStandard accStandard)
        {
            var page = ReportsManager.Load(report);
            page.HideNoActivityChbx.SetSelect(hideNoActivity);
            page.SelectAccountingStandard(accStandard);

            var launcher = ReportLaunchActions.RunStandard();
            Assert.That(launcher.ReportName, Contains.Substring(report.Name()));
            Assert.That(launcher.ReportFromAsDateTime, Is.EqualTo(new DateTime(1900, 1, 1)));
            Assert.That(launcher.ReportToAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
            Assert.That(launcher.ReportRunDateAsDateTime, Is.EqualTo(DateTime.Now).Within(TimeSpan.FromDays(1)));
        }


        //TODO remove logic that is based on Test Case number

        [Priority(2)]
        [TestCase(16957, ReportsEnum.EmployeeWagesReport)]
        [TestCase(16958, ReportsEnum.EmployeeWagesReport)]
        [TestCase(16956, ReportsEnum.EmployeeWagesReport)]
        public void ReportRunWebEmployeeWages(int TC, ReportsEnum report)
        {
            var page = ReportsManager.Load(report);
            if (TC == 16957)
            {
                page.SelectTaxTreatmentStatus("Pay with Exercise");
                page.SelectParticipantStatusInRadioList("Active");
            }
            if (TC == 16958)
            {
                page.SelectTaxTreatmentStatus("Form 1099");
                page.SelectParticipantStatusInRadioList("Terminated");
            }
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            if (TC == 16957)
            {
                Assert.That(launcher.TitleParametersAsString, Does.Contain("Status=Active"));
            }
            if (TC == 16958)
            {
                Assert.That(launcher.TitleParametersAsString, Does.Contain("Status=Terminated"));
            }
        }


        [Priority(2)]
        [TestCase(16962, ReportsEnum.VestingTaxEventSummary, "83b Vesting Event")]
        [TestCase(16963, ReportsEnum.VestingTaxEventSummary, "Vested Release")]
        [TestCase(16964, ReportsEnum.VestingTaxEventSummary, "Deferred Releases")]
        [TestCase(16965, ReportsEnum.VestingTaxEventSummary, "-- All --")]
        public void ReportRunWebVestingTaxEventSummary(int TC, ReportsEnum report, string value)
        {
            var page = ReportsManager.Load(report);
            page.SelectTransactionType(value);
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
        }


        [Priority(2)]
        [TestCase(16972, ReportsEnum.CommonEquivalentsDilutionSummary)]
        [TestCase(16973, ReportsEnum.CommonEquivalentsDilutionSummary)]
        [TestCase(16974, ReportsEnum.CommonEquivalentsDilutionSummary)]
        [TestCase(16975, ReportsEnum.CommonEquivalentsDilutionSummary)]
        public void ReportRunWebDilutionSummary(int TC, ReportsEnum report)
        {
            var page = ReportsManager.Load(report);
            page.FillMultiselectionCollection(new Dictionary<string, string> { { ReportLaunchMultiFields.FairValue, "All" } });
            // Adding filter by grant type added to decrease report processing time; no in original test-cases
            page.FillMultiselectionCollection(new Dictionary<string, string> { { ReportLaunchMultiFields.GrantType, "PNQ" } });
            if (TC == 16974)
            {
                page.FillMultiselectionCollection(new Dictionary<string, string> { { ReportLaunchMultiFields.FairValue, " Exclude Awards when FV = 0" } });
                page.SelectParticipantStatusInRadioList("Terminated");
            }
            if (TC == 16973)
            {
                page.FillMultiselectionCollection(new Dictionary<string, string> { { ReportLaunchMultiFields.FairValue, " Include Awards when FV = 0" } });
                page.SelectParticipantStatusInRadioList("Active");
            }
            if (TC == 16975)
            {
                page.SelectParticipantStatusInRadioList("Leave");
            }
            var launcher = ReportLaunchActions.RunStandard();
            StandardVerifications(launcher, report);
            Assert.That(launcher.TitleParametersAsString, Does.Contain("AwardType=PNQ"));
            if (TC == 16973)
            {
                Assert.That(launcher.TitleParametersAsString, Does.Contain("Status=Active"));
            }

            if (TC == 16974)
            {
                Assert.That(launcher.TitleParametersAsString, Does.Contain("Status=Terminated"));
            }

            if (TC == 16975)
            {
                Assert.That(launcher.TitleParametersAsString, Does.Contain("Status=Leave"));
            }
        }
    }
}
