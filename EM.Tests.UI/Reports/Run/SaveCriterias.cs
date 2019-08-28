using EM.BusinessLogic.Reports;
using EM.BusinessLogic.Reports.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    public class SaveCriterias : BaseDiabloTest
    {
        private string _oneItemSelected = "1 items selected";

        private string ReportTitle { get; set; }
        private ReportResponseFormat? ReportTypee { get; set; }
        private string ReportFrom { get; set; }
        private string ReportTo { get; set; }
        private string ReportPeriod { get; set; }

        /// <summary>
        /// Case 0 - No changes
        /// Case 1 - AddGrantNumberToFilter
        /// Case 2 - AddParticipantToFilter
        /// Case 3 - SetAwardDatesRange
        /// Case 4 - SelectParticipantStatus
        /// Case 5 - SelectParticipantStatus and AddParticipantToFilter
        /// </summary>
        /// <param name="page"></param>
        /// <param name="caseId"></param>
        protected void SpecialCases(ReportLaunchPage page, int caseId, string value = null)
        {
            switch (caseId)
            {
                case 0:
                    break;
                case 1:
                    page.AddGrantNumberToFilter("10");
                    break;
                case 2:
                    page.AddParticipantToFilter(ApiClient.GetEquityHolder(TestData.EquityHolderId.Solo).LastName);
                    break;
                case 3:
                    page.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
                    break;
                case 4:
                    page.SelectParticipantStatusInRadioList(value);
                    break;
                case 5:
                    page.AddParticipantToFilter(ApiClient.GetEquityHolder(TestData.EquityHolderId.Lcalresien).LastName);
                    page.SelectParticipantStatusInRadioList(value);
                    break;
                default:
                    break;
            }
        }

        protected static void PopulateDictionary(Dictionary<string, string> values)
        {
            values.Add(ReportLaunchMultiFields.ParticipantEmploymentInfo, "Director");
            values.Add(ReportLaunchMultiFields.State, TestData.State.California);
            values.Add(ReportLaunchMultiFields.Country, TestData.Country.UnitedStates);
            values.Add(ReportLaunchMultiFields.Subsidiary, "CUK");
            values.Add(ReportLaunchMultiFields.ExperienceGroup, "Bad");
            values.Add(ReportLaunchMultiFields.Plan, "Award Plan");
            values.Add(ReportLaunchMultiFields.GrantType, "CRSU");
            values.Add(ReportLaunchMultiFields.Department, "Empire");
            values.Add(ReportLaunchMultiFields.Title, "Captain");
            values.Add(ReportLaunchMultiFields.BranchOrLocation, "Yavin");
            values.Add(ReportLaunchMultiFields.Section, "East");
            values.Add(ReportLaunchMultiFields.AwardLabels, TestData.GrantLabel.HceLabel);
        }

        protected void VerifyAwardDatesRange(ReportLaunchPage page, DateTime from, DateTime to)
        {
            Assert.True(from - page.AwardDateRangeFrom < TimeSpan.FromDays(1));
            Assert.True(to - page.AwardDateRangeTo < TimeSpan.FromDays(1));
        }

        protected void ValidateMandatoryFields(ReportLaunchPage page, string criteriaName, ReportResponseFormat? reportType, string reportFrom, string reportTo, string reportPeriodType, string grantNumber, string participantInput, bool? isSummary)
        {
            var name = criteriaName;
            Driver.WaitForDiabloSpinner();

            if (reportType != null)
                Assert.That(page.ReportType, Is.EqualTo(reportType.GetDescription()));

            if (reportFrom != null)
                Assert.That(page.ReportDateRangeFromAsString, Is.EqualTo(reportFrom));

            if (reportTo != null)
                Assert.That(page.ReportDateRangeToAsString, Is.EqualTo(reportTo));

            if (reportPeriodType != null)
                Assert.That(page.ReportPeriodType, Is.EqualTo(reportPeriodType));

            if (grantNumber != null)
                Assert.That(page.GrantNumberInput, Is.EqualTo(grantNumber));

            if (participantInput != null)
                Assert.That(page.ParticipantInput, Is.EqualTo(participantInput));

            if (isSummary != null)
                Assert.That(page.IsSummary.Selected, Is.EqualTo(isSummary));
        }

        protected void VerifyMultiselectionFields(ReportLaunchPage page, Dictionary<string, string> values)
        {
            Driver.WaitForDiabloSpinner();
            foreach (var item in values)
            {
                var value = page.ReturnSelectedValueForMultiselect(item.Key);
                Assert.That(value, Is.EqualTo(item.Value), item.Key);
            }
        }

        [OneTimeTearDown]
        public void OneTimeTearDown()
        {
            var companyCriteria = Db.Database.EMS_REPORT_SELECTION_SETTINGS.Where(x => x.COMPANYID == CompanyId).ToList();
            if (!companyCriteria.Any())
                return;
            Db.Database.EMS_REPORT_SELECTION_SETTINGS.RemoveRange(companyCriteria);
            Db.Database.SaveChanges();
        }

        [Priority(2)]
        [TestCase(18254, "Plan FAS Parameter Report", "Sum3mary Web", ReportResponseFormat.Html, PeriodType.Quarterly)] //TODO incorrect implementation
        [TestCase(18256, "Rule 701 - Security Detail Report", "Rule3 701", ReportResponseFormat.Html, PeriodType.ExactDates)] //TODO incorrect implementation
        [TestCase(18255, "Executive Summary Compensation Table", "Summar3y Web", ReportResponseFormat.Html, PeriodType.ExactDates)] //TODO incorrect implementation
        public void SmallDictionaries(int tc, string rName, string cName, ReportResponseFormat type, string period)
        {
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));
            if (tc == 18254)
            {
                ReportFrom = null;
                ReportTo = null;
            }
            var values = new Dictionary<string, string>();
            var report = ReportsList.Load().Open(rName);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, true);
            if (tc == 18254)
                values.Add(ReportLaunchMultiFields.FasParameters, "Award Type");
            if (tc == 18256)
            {
                values.Add(ReportLaunchMultiFields.Section, "North");
                values.Add(ReportLaunchMultiFields.AwardLabels, TestData.GrantLabel.RankAndFileLabel);
            }
            if (tc == 18255)
            {
                values.Add(ReportLaunchMultiFields.HomeCountry, TestData.Country.UnitedStates);
                values.Add(ReportLaunchMultiFields.HostCountry, TestData.Country.UnitedStates);
            }
            report.FillMultiselectionCollection(values);
            report.RefreshPageAndSelectReportCriteria(cName);
            VerifyMultiselectionFields(report, values);
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, null, null, true);
        }

        [Priority(2)]

        [TestCase(18189, "All Awards - Expense Accrual - by Subsidiary", "Award Dates", false)] //TODO incorrect implementation
        [TestCase(18196, "Restricted Stock - Expense Accrual - by Award Type", "Eligibility FAS", true)] //TODO incorrect implementation
        public void DictionaryWithFas(int tc, string title, string cName, bool eligible)
        {
            ReportTypee = ReportResponseFormat.Csv;
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));
            ReportPeriod = PeriodType.ExactDates;
            var values = new Dictionary<string, string>();
            var report = ReportsList.Load().Open(title);
            report.FillMandatoryFields(cName, ReportTypee, ReportFrom, ReportTo, ReportPeriod, false);
            report.RetirementEligibleAwardsOnly.SetSelect(eligible);
            report.SelectAccountingStandard(AccStandard.FAS);
            if (tc == 18189)
            {
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
                report.IsFavorite.Select();
            }
            PopulateDictionary(values);
            values.Remove(ReportLaunchMultiFields.Title);
            values.Remove(ReportLaunchMultiFields.State);
            values.Remove(ReportLaunchMultiFields.ParticipantEmploymentInfo);
            values.Add(ReportLaunchMultiFields.TaxEntity, "NorthEast");
            report.FillMultiselectionCollection(values);
            report.RefreshPageAndSelectReportCriteria(cName);
            VerifyMultiselectionFields(report, values);
            Assert.That(report.RetirementEligibleAwardsOnly.Selected, Is.EqualTo(eligible));
            if (tc == 18189)
            {
                Assert.True(report.IsFavorite.Selected);
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            }
            Assert.That(report.AccountingStandard, Is.EqualTo("FAS"));
            ValidateMandatoryFields(report, cName, ReportTypee, ReportFrom, ReportTo, ReportPeriod, null, null, false);
        }

        [Priority(1)]

        [TestCase(18168, "Summary Web", ReportResponseFormat.Html, PeriodType.ExactDates, 0, true)] //TODO incorrect implementation
        [TestCase(18169, "F2ull Web", ReportResponseFormat.Html, PeriodType.Yearly, 1, false)] //TODO incorrect implementation
        [TestCase(18170, "F2ull Excel", ReportResponseFormat.Csv, PeriodType.Quarterly, 1, false)]//TODO incorrect implementation
        [TestCase(18171, "Fu2ll Tab-Del", ReportResponseFormat.Txt, PeriodType.Monthly, 2, false)]//TODO incorrect implementation
        public void RestrictedAwardStatus(int tc, string cName, ReportResponseFormat type, string period, int sCase, bool? isSummary)
        {
            ReportTitle = "Restricted Award Status";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));
            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isSummary);
            SpecialCases(report, sCase);
            report.RefreshPageAndSelectReportCriteria(cName);
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, sCase == 1 ? _oneItemSelected : null, sCase == 2 ? _oneItemSelected : null, isSummary);
        }

        [Priority(2)]

        [TestCase(18173, "Summary Web", ReportResponseFormat.Html, PeriodType.ExactDates, 0, true, false)]//TODO incorrect implementation
        [TestCase(18174, "Full W7eb", ReportResponseFormat.Html, PeriodType.Yearly, 3, true, true)]//TODO incorrect implementation
        [TestCase(18175, "Fu7ll Excel", ReportResponseFormat.Csv, PeriodType.Quarterly, 0, false, false)]//TODO incorrect implementation
        [TestCase(18176, "Fu7ll TabDel", ReportResponseFormat.Txt, PeriodType.Monthly, 2, false, false)]//TODO incorrect implementation
        public void OptionSarExercisesReport(int tc, string cName, ReportResponseFormat type, string period, int sCase, bool? isSum, bool fav)
        {
            ReportTitle = "Option & SAR Exercises Report";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isSum);
            SpecialCases(report, sCase);
            if (fav)
                report.IsFavorite.Select();
            report.RefreshPageAndSelectReportCriteria(cName);
            if (fav)
                Assert.True(report.IsFavorite.Selected);
            if (sCase == 3)
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, sCase == 1 ? _oneItemSelected : null, sCase == 2 ? _oneItemSelected : null, isSum);
        }

        [Priority(1)]

        [TestCase(18178, "Summary Web", ReportResponseFormat.Html, PeriodType.ExactDates, 0, true, false, null)]//TODO incorrect implementation
        [TestCase(18179, "Full W4eb", ReportResponseFormat.Html, PeriodType.Yearly, 0, false, true, null)]//TODO incorrect implementation
        [TestCase(18181, "Full Tab-De4l  Leave", ReportResponseFormat.Txt, PeriodType.Monthly, 4, false, false, "Leave")]//TODO incorrect implementation
        [TestCase(18182, "Full Tab-D4el, Filters", ReportResponseFormat.Txt, PeriodType.ExactDates, 5, false, false, "Terminated")]//TODO incorrect implementation
        public void OptionsOutstanding(int tc, string cName, ReportResponseFormat type, string period, int sCase, bool? isSum, bool favorite, string partState)
        {
            ReportTitle = "Options Outstanding";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isSum);
            SpecialCases(report, sCase, partState);
            if (favorite)
                report.IsFavorite.Select();
            report.RefreshPageAndSelectReportCriteria(cName);
            if (sCase == 4 || sCase == 5)
                Assume.That(report.ParticipantStatus, Is.EqualTo(partState), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, sCase == 1 ? _oneItemSelected : null, sCase == 2 ? _oneItemSelected : null, isSum);
        }

        [Priority(2)]

        [TestCase(18183, "Summary Web", ReportResponseFormat.Html, PeriodType.ExactDates, 0, true, false, null)]//TODO incorrect implementation
        [TestCase(18184, "Ful1l Web", ReportResponseFormat.Html, PeriodType.Yearly, 0, false, true, null)]//TODO incorrect implementation
        [TestCase(18186, "Ful1l Tab-Del  Leave", ReportResponseFormat.Txt, PeriodType.Monthly, 5, false, false, "Leave")]//TODO incorrect implementation
        [TestCase(18187, "Full Ta1b-Del  Filters  Terminated", ReportResponseFormat.Txt, PeriodType.ExactDates, 4, false, false, "Terminated")]//TODO incorrect implementation
        public void OptionsGranted(int tc, string cName, ReportResponseFormat type, string period, int sCase, bool? isSum, bool fav, string state)
        {
            ReportTitle = "Options Granted";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isSum);
            SpecialCases(report, sCase, state);
            if (fav)
                report.IsFavorite.Select();
            report.RefreshPageAndSelectReportCriteria(cName);
            if (sCase == 4 || sCase == 5)
                Assume.That(report.ParticipantStatus, Is.EqualTo(state), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, sCase == 1 ? _oneItemSelected : null, sCase == 2 ? _oneItemSelected : null, isSum);
        }

        [Priority(2)]

        [TestCase(18188, "Summ QE dates", ReportResponseFormat.Html, true, AccStandard.IFRS, false)]//TODO incorrect implementation
        [TestCase(18190, "Tab-Del specific dates", ReportResponseFormat.Txt, false, AccStandard.FAS, true)]//TODO incorrect implementation
        public void AllAwardsExpenseAccrualSubsidiary(int tc, string tcDesc, ReportResponseFormat type, bool? isSum, AccStandard standard, bool status)
        {
            var cName = "Expense Accrual Summ QE dates";
            ReportTitle = "All Awards - Expense Accrual - by Subsidiary";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));
            ReportPeriod = PeriodType.ExactDates;

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, ReportPeriod, isSum);
            report.RetirementEligibleAwardsOnly.SetSelect(status);
            report.SelectAccountingStandard(standard);
            report.RefreshPageAndSelectReportCriteria(cName);
            Assert.That(report.RetirementEligibleAwardsOnly.Selected, Is.EqualTo(status));
            Assert.That(report.AccountingStandard, Is.EqualTo(standard.ToString()));
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, ReportPeriod, null, null, isSum);
        }

        [Priority(2)]

        [TestCase(18191, "Vest QE dates", ReportResponseFormat.Html, PeriodType.Monthly, 4, true, false, "Active")]//TODO incorrect implementation
        [TestCase(18192, "Exac2 Dates", ReportResponseFormat.Csv, PeriodType.ExactDates, 5, false, true, "Leave")]//TODO incorrect implementation
        [TestCase(18193, "Vest Test Criteria", ReportResponseFormat.Csv, PeriodType.Quarterly, 5, true, true, "-- All --")]//TODO incorrect implementation
        public void RestrictedStockFutureVesting(int tc, string name, ReportResponseFormat type, string period, int scase, bool? isSum, bool fav, string state)
        {
            ReportTitle = "Restricted Stock Future Vesting";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(name, type, ReportFrom, ReportTo, period, isSum);
            Driver.ScrollToTop();
            SpecialCases(report, scase, state);
            if (tc == 18192)
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
            if (fav)
                report.IsFavorite.Select();
            report.RefreshPageAndSelectReportCriteria(name);
            if (tc == 18192)
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            if (scase == 4 || scase == 5)
                Assume.That(report.ParticipantStatus, Is.EqualTo(state), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            ValidateMandatoryFields(report, name, type, ReportFrom, ReportTo, period, scase == 1 ? _oneItemSelected : null, scase == 2 ? _oneItemSelected : null, isSum);
        }

        [Priority(1)]

        [TestCase(18195, "Web No FAS", ReportResponseFormat.Html, PeriodType.ExactDates, false, AccStandard.FAS, false)]//TODO incorrect implementation
        [TestCase(18196, "Tab-Del with IFRS", ReportResponseFormat.Txt, PeriodType.Yearly, true, AccStandard.IFRS, true)]//TODO incorrect implementation
        public void RSExpAccrWebNoRetirementEligibilityFAS(int tc, string cNam, ReportResponseFormat type, string period, bool? isSum, AccStandard standard, bool status)
        {
            ReportTitle = "Restricted Stock - Expense Accrual - by Award Type";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cNam, type, ReportFrom, ReportTo, period, isSum);
            if (tc == 18195)
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
            report.RetirementEligibleAwardsOnly.SetSelect(status);
            report.SelectAccountingStandard(standard);
            report.RefreshPageAndSelectReportCriteria(cNam);
            if (tc == 18195)
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            Assert.That(report.RetirementEligibleAwardsOnly.Selected, Is.EqualTo(status));
            Assert.That(report.AccountingStandard, Is.EqualTo(standard.ToString()));
            ValidateMandatoryFields(report, cNam, type, ReportFrom, ReportTo, period, null, null, isSum);
        }

        [Priority(2)]

        [TestCase(18198, "Web QE", ReportResponseFormat.Html, null, 4, true, "Active")]//TODO incorrect implementation
        [TestCase(18199, "Excel Specific Dates", ReportResponseFormat.Csv, PeriodType.ExactDates, 4, false, "Leave")]//TODO incorrect implementation
        [TestCase(18200, "Tab-Del Specific Dates", ReportResponseFormat.Txt, PeriodType.Quarterly, 4, false, "Terminated")]//TODO incorrect implementation
        [TestCase(18201, "Web Exact dates All status", ReportResponseFormat.Html, PeriodType.ExactDates, 4, false, "-- All --")]//TODO incorrect implementation
        public void NameAndAddressList(int tc, string cName, ReportResponseFormat type, string period, int specCase, bool? isSummary, string state)
        {
            ReportTitle = "Name and Address List";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));
            period = null;

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isSummary);
            SpecialCases(report, specCase, state);
            report.RefreshPageAndSelectReportCriteria(cName);
            if (specCase == 4)
                Assume.That(report.ParticipantStatus, Is.EqualTo(state), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, null, null, isSummary);
        }

        [Priority(1)]

        [TestCase(18202, "Save test criteria 2", ReportResponseFormat.Html, PeriodType.Yearly, 2, false)]
        [TestCase(18203, "Use test criteria 2", ReportResponseFormat.Html, PeriodType.Monthly, 0, false)]
        [TestCase(18204, "Start with test then change", ReportResponseFormat.Html, PeriodType.Monthly, 0, true)]
        [TestCase(18205, "with Excel", ReportResponseFormat.Csv, PeriodType.Quarterly, 0, false)]//TODO incorrect implementation
        [TestCase(18206, "with Web", ReportResponseFormat.Html, PeriodType.ExactDates, 0, false)]//TODO incorrect implementation
        [TestCase(18214, "Yearly", ReportResponseFormat.Html, PeriodType.Yearly, 2, false)]
        [TestCase(18215, "Exact Dates", ReportResponseFormat.Csv, PeriodType.ExactDates, 0, false)]
        [TestCase(18216, "Web Yearly", ReportResponseFormat.Html, PeriodType.Yearly, 0, false)]
        [TestCase(18217, "Excel Exact Dates", ReportResponseFormat.Csv, PeriodType.ExactDates, 0, false)]
        [TestCase(18218, "Web Yearly", ReportResponseFormat.Html, PeriodType.Yearly, 0, false)]
        [TestCase(18219, "Excel Exact Dates", ReportResponseFormat.Csv, PeriodType.ExactDates, 0, false)]
        public void OptionForfeitures(int tc, string name, ReportResponseFormat type, string period, int sace, bool? isSum)
        {
            if (18201 < tc && tc < 18207)
                ReportTitle = "Option Forfeitures";
            if (18213 < tc && tc < 18218)
                ReportTitle = "Restricted Stock Daily Transaction Recap";
            if (tc == 18218 || tc == 18219)
                ReportTitle = "Option Grants - Expense Accrual - by Department";
            type = ReportResponseFormat.Html;
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(name, type, ReportFrom, ReportTo, period, isSum);
            SpecialCases(report, sace);
            report.RefreshPageAndSelectReportCriteria(name);
            ValidateMandatoryFields(report, name, type, ReportFrom, ReportTo, period, null, sace == 2 ? _oneItemSelected : null, isSum);
        }

        [Priority(2)]

        [TestCase(18207, "with Report Range", ReportResponseFormat.Html, PeriodType.Yearly, false, AccStandard.FAS, false)]
        [TestCase(18208, "with with exact dates", ReportResponseFormat.Html, PeriodType.Monthly, false, AccStandard.IFRS, false)]
        [TestCase(18209, "Specific dates by quarter", ReportResponseFormat.Csv, PeriodType.Quarterly, false, AccStandard.FAS, false)]
        [TestCase(18210, "fic by exact dates", ReportResponseFormat.Txt, PeriodType.ExactDates, false, AccStandard.IFRS, true)]
        [TestCase(18211, "Web Yearly", ReportResponseFormat.Html, PeriodType.Yearly, false, AccStandard.FAS, null)]
        [TestCase(18212, "Excel Monthly", ReportResponseFormat.Csv, PeriodType.Monthly, false, AccStandard.IFRS, null)]
        [TestCase(18234, "Hide FAS and All FV", ReportResponseFormat.Html, PeriodType.Yearly, false, AccStandard.FAS, true)]
        [TestCase(18235, "No Hide, IFRS, and fv=0", ReportResponseFormat.Csv, PeriodType.ExactDates, false, AccStandard.IFRS, false)]
        [TestCase(18236, "No Hide, FAS and All FV", ReportResponseFormat.Html, PeriodType.Yearly, false, AccStandard.IFRS, false)]
        public void OptionGrantsExpenseAccrualAwardType(int tc, string cName, ReportResponseFormat type, string period, bool? isUsm, AccStandard standard, bool? status)
        {
            if (18206 < tc && tc < 18211)
                ReportTitle = "Option Grants - Expense Accrual - by Award Type";
            if (tc == 18211 || tc == 18212)
                ReportTitle = "Award Detail";
            if (18233 < tc && tc < 18237)
                ReportTitle = "Disclosure Report - RS Award Summary";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, isUsm);
            if (tc == 18211)
                report.AddGrantNumberToFilter("10");
            if (tc == 18208)
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
            if (status != null)
                if (18233 < tc && tc < 18237)
                    report.SetHideNoActivityChbx((bool)status);
                else
                    report.RetirementEligibleAwardsOnly.SetSelect((bool)status);
            report.SelectAccountingStandard(standard);
            report.RefreshPageAndSelectReportCriteria(cName);
            if (tc == 18208)
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            if (status != null)
                if (18233 < tc && tc < 18237)
                    Assert.That(report.HideNoActivityChbx.Selected, Is.EqualTo(status));
                else
                    Assert.That(report.RetirementEligibleAwardsOnly.Selected, Is.EqualTo(status));
            Assert.That(report.AccountingStandard, Is.EqualTo(standard.ToString()));
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, null, null, isUsm);
        }

        [Priority(2)]
        [TestCase(18220, ReportsEnum.DisclosureOptionSummary, ReportResponseFormat.Html, PeriodType.Yearly, true, "FAS", "-- All --")]
        [TestCase(18221, ReportsEnum.DisclosureOptionSummary, ReportResponseFormat.Csv, PeriodType.ExactDates, false, "IFRS", "Include Awards when FV = 0")]
        [TestCase(18222, ReportsEnum.DisclosureOptionSummary, ReportResponseFormat.Html, PeriodType.Monthly, false, "FAS", "-- All --")]
        [TestCase(18237, ReportsEnum.DisclosureOptionDetail, ReportResponseFormat.Html, PeriodType.Quarterly, true, "FAS", "-- All --")]
        [TestCase(18238, ReportsEnum.DisclosureOptionDetail, ReportResponseFormat.Csv, PeriodType.ExactDates, false, "IFRS", "Include Awards when FV = 0")]
        [TestCase(18239, ReportsEnum.DisclosureOptionDetail, ReportResponseFormat.Html, PeriodType.Yearly, false, "FAS", "-- All --")]
        public void DisclosureReport(int tc, ReportsEnum reportsEnum, ReportResponseFormat type, string period, bool hide, string standard, string fv)
        {
            const bool isSummary = false;
            var criteriaName = GetNextName().ToLower();
            var reportFrom = DateTime.Today.AddYears(-4).AddMonths(-6);
            var reportTo = DateTime.Today.AddYears(-1).AddMonths(-1);

            var graph = new ReportFilterGraph() { IsSummary = isSummary, };
            graph.Filters.Add(ReportFilterFactory.ReportType(type));
            graph.Filters.Add(ReportFilterFactory.ReportDateRange(reportFrom, reportTo));
            graph.Filters.Add(ReportFilterFactory.MonthQuarter(period));
            graph.Filters.Add(ReportFilterFactory.AcctStandard(standard));
            graph.Filters.Add(ReportFilterFactory.FairValue(fv));

            var page = ReportsManager.Load(reportsEnum);
            page.SetReportFilterGraph(graph);
            page.HideNoActivityChbx.SetSelect(hide);
            page.EnterCriteriaName(criteriaName);
            page.SaveReportParameters();

            TestTemporaryEntities.QueueDisposal(() => Db.DeleteReportCriteria(CompanyId, criteriaName, reportsEnum.Code()));

            page.Reload();
            page.SelectCriteriaId(criteriaName);
            Assert.That(page.HideNoActivityChbx.Selected, Is.EqualTo(hide));
            Assert.That(page.AccountingStandard, Is.EqualTo(standard));
            Assert.That(page.ReportTypeAsEnum, Is.EqualTo(type));
            Assert.That(page.ReportDateRangeFrom, Is.EqualTo(reportFrom).Within(TimeSpan.FromDays(1)));
            Assert.That(page.ReportDateRangeTo, Is.EqualTo(reportTo).Within(TimeSpan.FromDays(1)));
            Assert.That(page.ReportPeriodType, Is.EqualTo(period));
            Assert.That(page.IsSummary.Selected, Is.EqualTo(isSummary));

            Assume.That(page.ReturnSelectedValueForMultiselect(ReportLaunchMultiFields.FairValue), Is.EqualTo(fv),
                "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
        }

        [Priority(2)]

        [TestCase(18223, "Yearly", ReportResponseFormat.Html, PeriodType.Yearly)]
        [TestCase(18224, "Exac1 Dates", ReportResponseFormat.Csv, PeriodType.ExactDates)]
        [TestCase(18225, "Dates FAS", ReportResponseFormat.Txt, PeriodType.Monthly)]
        public void OptionGrantsFairValueAwardType(int tc, string cName, ReportResponseFormat type, string period)
        {
            ReportTitle = "Option Grants - Fair Value - by Award Type";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, false);
            if (tc != 18223)
            {
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
                report.SelectAccountingStandard(AccStandard.FAS);
            }
            report.RefreshPageAndSelectReportCriteria(cName);
            if (tc != 18223)
            {
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
                Assert.That(report.AccountingStandard, Is.EqualTo("FAS"));
            }
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, null, null, false);
        }

        [Priority(2)]

        [TestCase(18226, "Active", ReportResponseFormat.Html, PeriodType.Yearly, 4, "Active")]
        [TestCase(18227, "Leave", ReportResponseFormat.Csv, PeriodType.ExactDates, 5, "Leave")]
        [TestCase(18228, "Terminated", ReportResponseFormat.Html, PeriodType.Monthly, 4, "Terminated")]
        [TestCase(18229, "All2", ReportResponseFormat.Html, PeriodType.Yearly, 5, "-- All --")]
        [TestCase(18230, "Terminated2", ReportResponseFormat.Csv, PeriodType.ExactDates, 4, "Terminated")]
        [TestCase(18231, "Active2", ReportResponseFormat.Txt, PeriodType.Quarterly, 4, "Active")]
        [TestCase(18449, "090 and 091", ReportResponseFormat.Html, PeriodType.ExactDates, 0, null)]
        public void PayrollTaxReport(int tc, string cName, ReportResponseFormat type, string period, int specCase, string state)
        {
            if (tc < 18229 && tc > 18225)
                ReportTitle = "Payroll Tax Report";
            if (tc > 18228 && tc < 18232)
                ReportTitle = "Restricted Stock Cancellation Report";
            if (tc == 18449)
                ReportTitle = "Restricted Award Status";
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(cName, type, ReportFrom, ReportTo, period, false);
            SpecialCases(report, specCase, state);
            if (tc == 18230)
                report.EnterEquityHolder("Polyonekiss");
            report.RefreshPageAndSelectReportCriteria(cName);
            if (tc == 18230)
                Assert.That(report.EquityHolderId, Is.EqualTo("Polyonekiss"));

            if (state != null) Assume.That(report.ParticipantStatus, Is.EqualTo("Bug 37540: UX - Report criteria does not properly save the Fair Value parameter"));
            ValidateMandatoryFields(report, cName, type, ReportFrom, ReportTo, period, null, specCase == 5 ? _oneItemSelected : null, false);
        }

        [Priority(2)]

        [TestCase(18240, "Stock Option Daily Transaction Recap", "all", ReportResponseFormat.Html, PeriodType.Monthly, 0, null, null)]
        [TestCase(18241, "Stock Option Daily Transaction Recap", "person specific", ReportResponseFormat.Csv, PeriodType.ExactDates, 2, null, null)]
        [TestCase(18242, "Stock Option Daily Transaction Recap", "All with Tab", ReportResponseFormat.Txt, PeriodType.Monthly, 0, null, null)]
        [TestCase(18243, "Employee Wages Report", "All1", ReportResponseFormat.Html, PeriodType.Yearly, 4, "-- All --", "-- All --")]
        [TestCase(18244, "Employee Wages Report", "Pa2 with Excel", ReportResponseFormat.Csv, PeriodType.ExactDates, 4, "Terminated", "Pay with Exercise")]
        [TestCase(18245, "Employee Wages Report", "Active Form 1099", ReportResponseFormat.Txt, PeriodType.Monthly, 4, "Active", "Form 1099")]
        [TestCase(18248, "Option Future Vesting", "Active For1 1099", ReportResponseFormat.Txt, PeriodType.Monthly, 4, "Active", null)]
        [TestCase(18246, "Option Future Vesting", "date Spec ES all", ReportResponseFormat.Txt, PeriodType.Monthly, 4, "-- All --", null)]
        [TestCase(18247, "Option Future Vesting", "Pay with Excel", ReportResponseFormat.Txt, PeriodType.Monthly, 5, "Terminated", null)]
        public void DiffReports(int tc, string title, string name, ReportResponseFormat type, string period, int specCase, string state, string taxStatus)
        {
            ReportFrom = DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6));
            ReportTo = DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1));

            var report = ReportsList.Load().Open(title);
            report.FillMandatoryFields(name, type, ReportFrom, ReportTo, period, false);
            SpecialCases(report, specCase, state);
            if (tc == 18246 || tc == 18247)
                report.SetAwardDatesRange(DiabloHelper.Date(DateTime.Now.AddYears(-4).AddMonths(-6)), DiabloHelper.Date(DateTime.Now.AddYears(-1).AddMonths(-1)));
            if (taxStatus != null)
                report.SelectTaxTreatmentStatus(taxStatus);
            report.RefreshPageAndSelectReportCriteria(name);
            if (state != null) Assume.That(report.ParticipantStatus, Is.EqualTo(state), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            if (taxStatus != null) Assert.That(report.TaxTreatment, Is.EqualTo(taxStatus));
            if (tc == 18246 || tc == 18247)
                VerifyAwardDatesRange(report, DateTime.Now.AddYears(-4).AddMonths(-6), DateTime.Now.AddYears(-1).AddMonths(-1));
            ValidateMandatoryFields(report, name, type, ReportFrom, ReportTo, period, specCase == 1 ? _oneItemSelected : null, specCase == 2 ? _oneItemSelected : null, false);
        }

        [Priority(2)]

        [TestCase(18249, "83b", ReportResponseFormat.Html, "-- All --", "83b Vesting Event")]
        [TestCase(18250, "Vested Release", ReportResponseFormat.Html, "Active", "Vested Release")]
        [TestCase(18251, "Deferred Release", ReportResponseFormat.Csv, "Terminated", "Deferred Releases")]
        [TestCase(18252, "All Transactions", ReportResponseFormat.Csv, "-- All --", "-- All --")]
        [TestCase(18253, "Capitalization Table Summary", null, null, null)]
        public void RestrictedAwardVestingTaxEventSummary(int tc, string name, ReportResponseFormat? type, string status, string trType)
        {
            ReportTitle = "Restricted Award Vesting & Tax Event Summary";
            if (tc == 18253)
                ReportTitle = "Capitalization Table Summary";
            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(name, type, null, null, null, false);
            if (status != null)
                report.SelectParticipantStatusInRadioList(status);
            if (trType != null)
                report.SelectTransactionType(trType);
            report.RefreshPageAndSelectReportCriteria(name);
            if (status != null)
            {
                Assert.That(report.TransactionType, Is.EqualTo(trType));
                Assume.That(report.ParticipantStatus, Is.EqualTo("Bug 37540: UX - Report criteria does not properly save the Fair Value parameter"));
            }
            ValidateMandatoryFields(report, name, type, null, null, null, null, null, false);
        }

        [Priority(2)]

        [TestCase(18259, "Awards all status FV=all", "75", "25", "20", AccStandard.FAS, "-- All --", true, null)]
        [TestCase(18260, "Awards, Active, Inc FV=0", "9", "30", "25", AccStandard.FAS, "Active", true, "Participating Awards Only")]
        [TestCase(18262, "Awards, Leave Status, FV=all", "10", "30", "30", AccStandard.FAS, "Leave", true, null)]
        [TestCase(18261, "But Par, Term, Exc FV=0", "8", "27", "24", AccStandard.IFRS, "Terminated", false, "All but Participating Awards")]
        public void CommonEquivalentsDilutionSummary(int tc, string name, string ff, string tr, string hmp, AccStandard standard, string status, bool fv, string twoClass)
        {
            ReportTitle = "Common Equivalents - Dilution Summary";
            var values = new Dictionary<string, string>();
            var report = ReportsList.Load().Open(ReportTitle);
            report.FillMandatoryFields(name, null, null, null, null, false);
            report.SetValuesForCommonEquivalents(ff, tr, hmp);
            report.SelectAccountingStandard(standard);
            if (twoClass != null)
            {
                report.SelectTwoClass(twoClass);
            }
            report.SelectParticipantStatusInRadioList(status);
            if (fv)
            {
                values.Add(ReportLaunchMultiFields.FairValue, "Select");
                report.FillMultiselectionCollection(values);
            }
            report.RefreshPageAndSelectReportCriteria(name);
            if (fv)
                VerifyMultiselectionFields(report, values);

            Assert.That(report.ForfeiturePercentage, Is.EqualTo(ff));
            Assert.That(report.TaxRate, Is.EqualTo(tr));
            Assert.That(report.HypotheticalMarketPrice, Is.EqualTo(hmp));

            Assert.That(report.AccountingStandard, Is.EqualTo(standard.ToString()));
            Assume.That(report.TwoClass, Is.EqualTo(twoClass ?? "Select"), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");
            Assume.That(report.ParticipantStatus, Is.EqualTo(status), "Bug 37540: UX - Report criteria does not properly save the Fair Value parameter");

            ValidateMandatoryFields(report, name, null, null, null, null, null, null, false);
        }
    }
}
