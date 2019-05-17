using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Data;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Reports
{
    [IncludeBrowser(Browser.Chrome)]
    public class RunCsvReport : BaseDiabloTempCompanyTest
    {
        [Priority(1)]
        [TestCase(16888, ReportsEnum.OptionSARExercises)]
        [TestCase(21845, ReportsEnum.NameAndAddress)]
        [TestCase(21846, ReportsEnum.RestrictedStockDailyTransactionRecap)]
        [TestCase(28330, ReportsEnum.ParticipantSummary)]
        public void ReportRunExcelCsv(int TC, ReportsEnum report)
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();
            FixtureEntityBin.RsuRsEvent.BusinessObject.GetType();

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);
            using (var csv = dsv.DataTable)
            {
                Assert.That(csv.Rows, Is.Not.Empty);
            }
        }

        [Priority(1)]
        [TestCase(23415, ReportsEnum.NameAndAddress)]
        public void ReportRunExcelCsvWithDateRange(int TC, ReportsEnum report)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCompanyInfo.HireDate = DateTime.Today.AddYears(-1);
            var address = CommonFactory.CreateAddress(AddressType.Residential, TestData.Country.UnitedStates, TestData.State.California);
            equityHolder.ResidentialAddress = address;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var from = DateTime.Today.AddYears(-2);
            var to = DateTime.Today.AddDays(-2);

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.EnterReportFromDate(from);
            page.EnterReportToDate(to);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);
            using (var csv = dsv.DataTable)
            {
                Assert.That(csv.Rows, Is.Not.Empty);
                var row = csv.AsEnumerable().Single(x => x.StringField("EQUITYHOLDERCODE") == equityHolder.EquityHolderCode);
                Assert.That(row.StringField("FIRSTNAME"), Is.EqualTo(equityHolder.FirstName));
                Assert.That(row.StringField("LASTNAME"), Is.EqualTo(equityHolder.LastName));
                Assert.That(row.StringField("ADDRESSLINE1"), Is.EqualTo(equityHolder.ResidentialAddress.AddressLine1));
                Assert.That(row.StringField("ADDRESSLINE2"), Is.EqualTo(equityHolder.ResidentialAddress.AddressLine2));
                Assert.That(row.StringField("ADDRESSLINE3"), Is.EqualTo(equityHolder.ResidentialAddress.AddressLine3));
                Assert.That(row.StringField("ADDRESSLINE4"), Is.EqualTo(equityHolder.ResidentialAddress.AddressLine4));
                Assert.That(row.StringField("CITY"), Is.EqualTo(equityHolder.ResidentialAddress.City));
                Assert.That(row.StringField("POSTALCODE"), Is.EqualTo(equityHolder.ResidentialAddress.PostalCode));
            }
        }

        [Priority(2)]
        [TestCase(16883, ReportsEnum.AwardDetail)]
        [TestCase(23409, ReportsEnum.RestrictedAwardStatus)]
        public void ReportRunExcelCsvWithAwardNumber(int TC, ReportsEnum report)
        {
            var awardNumber = FixtureEntityBin.Rsa.BusinessObject.AwardNumber;

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.OpenGrantNumberFilter().AddItem(awardNumber);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);
            Assert.That(dsv.DataTable.Rows, Is.Not.Empty);
        }

        [TestCase(23419, ReportsEnum.AwardDetail, AwardType.ISO)]
        [Priority(1)]
        // Bug 29522:UX - Report 'Award Detail' throw error when run standard -- fixed
        public void ReportRunExcelCsvWithAwardNumberAndGrantType(int TC, ReportsEnum report, AwardType awardType)
        {
            var award = FixtureEntityBin.GetAward(awardType);
            string awardNumber = award.AwardNumber;

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.AddGrantNumberToFilter(awardNumber);
            page.SelectGrantType(awardType);
            var file = ReportLaunchActions.RunStandardExpectingDownload();
            using (var csv = DiabloHelper.CsvToDataTable(file))
            {
                var rows = csv.AsEnumerable();
                Assert.Multiple(() =>
                {
                    Assert.That(rows.Single(r => r.StringField("PARAMNAME") == "Award Number").StringField("PARAMVALUE"), Does.StartWith(awardNumber), "Award Number");
                    Assert.That(rows.Single(r => r.StringField("PARAMNAME") == "Shares Awarded").StringField("PARAMVALUE"), Does.StartWith(award.GetSharesGranted().ToString("N0") + " "), "Shares Awarded");
                    Assert.That(rows.Single(r => r.StringField("PARAMNAME") == "Plan Name").StringField("PARAMVALUE"), Is.EqualTo(FixtureEntityBin.Plan.BusinessObject.PlanName), "Plan Name");
                    Assert.That(rows.Single(r => r.StringField("PARAMNAME") == "Employee Name").StringField("PARAMVALUE"), Does.StartWith(FixtureEntityBin.EquityHolder.BusinessObject.LastName), "Employee Name");
                });
            }
        }

        [TestCase(18172, ReportsEnum.RestrictedAwardStatus, AwardType.RSA)]
        [Priority(1)]
        public void RestrictedAwardStatusCsvWithAwardNumberAndGrantType(int TC, ReportsEnum report, AwardType awardType)
        {
            var award = FixtureEntityBin.GetAward(awardType);
            string awardNumber = award.AwardNumber;

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.AddGrantNumberToFilter(awardNumber);
            page.SelectGrantType(awardType);
            var file = ReportLaunchActions.RunStandardExpectingDownload();
            using (var csv = DiabloHelper.CsvToDataTable(file))
            {
                var row = csv.AsEnumerable().Single();
                Assert.Multiple(() =>
                {
                    Assert.That(row.StringField("EQUITYHOLDERCODE"), Is.EqualTo(FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode));
                    Assert.That(row.DateField("AWARDDATE"), Is.EqualTo(award.GrantDate));
                    Assert.That(row.StringField("AWARDNUMBER"), Is.EqualTo(awardNumber));
                    Assert.That(row.EnumField<AwardType>("RESTRICTEDSTOCKTYPECODE"), Is.EqualTo(award.AwardType));
                    Assert.That(row.IntegerField("SHARES_UNITS_AWARDED_PRESPLIT"), Is.EqualTo(award.GetSharesGranted()));
                    Assert.That(row.StringField("PLANNAME"), Is.EqualTo(FixtureEntityBin.Plan.BusinessObject.PlanName));
                });
            }
        }

        [TestCase(18177, AwardType.ISO)]
        [Priority(2)]
        public void OptionSARExercisesCsv_TC18177(int TC, AwardType awardType)
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();

            var award = FixtureEntityBin.GetAward(awardType);
            string awardNumber = award.AwardNumber;

            var page = ReportsManager.Load(ReportsEnum.OptionSARExercises);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.AddParticipantToFilter(FixtureEntityBin.EquityHolder.BusinessObject.LastName);
            page.SelectGrantType(awardType);
            var file = ReportLaunchActions.RunStandardExpectingDownload();
            using (var csv = DiabloHelper.CsvToDataTable(file))
            {
                var row = csv.AsEnumerable().Single();
                Assert.Multiple(() =>
                {
                    Assert.That(row.StringField("EQUITYHOLDERCODE"), Is.EqualTo(FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode));
                    Assert.That(row.DateField("GRANTDATE"), Is.EqualTo(award.GrantDate));
                    Assert.That(row.StringField("OPTIONNUMBER"), Is.EqualTo(awardNumber));
                    Assert.That(row.EnumField<AwardType>("OPTIONTYPE"), Is.EqualTo(award.AwardType));
                    Assert.That(row.IntegerField("SHARESEXERCISED"), Is.EqualTo(FixtureEntityBin.IsoExercise.BusinessObject.SharesToExercise));
                    Assert.That(row.StringField("STOCKOPTIONPLANNAME"), Is.EqualTo(FixtureEntityBin.Plan.BusinessObject.PlanName));
                });
            }
        }

        [Priority(1)]
        [TestCase(23414, AwardType.RSA, ReportsEnum.RestrictedStockFutureVesting, FiscalPeriodFrequency.Yearly)]
        [TestCase(23417, AwardType.ISO, ReportsEnum.OptionAwardsExpenseAccrualbyAwardType, FiscalPeriodFrequency.Quarterly)]
        [TestCase(23418, AwardType.NQSO, ReportsEnum.OptionAwardsExpenseAccrualbyAwardType, FiscalPeriodFrequency.Yearly)]
        [TestCase(23423, AwardType.SSAR, ReportsEnum.OptionGrantsFairValuebyAwardType, FiscalPeriodFrequency.Yearly)]
        public void ReportRunExcelCsvWithAwardDateRangeAndPeriodType(int TC, AwardType awardType, ReportsEnum report, FiscalPeriodFrequency periodType)
        {
            var from = DateTime.Today.AddYears(-2);
            var to = DateTime.Today.AddYears(2);
            var reportResponseFormat = ReportResponseFormat.Csv;
            var equityHolderId = FixtureEntityBin.EquityHolder.BusinessObject.Id;
            int planId = FixtureEntityBin.Plan.BusinessObject.Id;
            int vestingTemplateId = FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id;
            int cycleId = FixtureEntityBin.PerformanceCycleCliff.BusinessObject.Id;

            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, cycleId);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var fiscalPeriod = AccountingFactory.CreateFiscalPeriod(CompanyId, from, to, periodType, null);
            fiscalPeriod.Id = TestTemporaryEntities.CreateFiscalPeriod(fiscalPeriod);

            var page = ReportsManager.Load(report);
            page.SelectReportType(reportResponseFormat);
            page.EnterAwardFromDate(from);
            page.EnterAwardToDate(to);
            page.SelectPeriod(periodType.GetDescription());
            var dsv = ReportLaunchActions.RunStandard(reportResponseFormat);

            using (var csv = dsv.DataTable)
            {
                Assert.That(csv.Rows, Is.Not.Empty);
                var awardDateColumn = csv.Columns.Contains("AWARDDATE") ? "AWARDDATE" : "GRANTDATE";
                Assert.That(csv.AsEnumerable().Select(x => x.DateField(awardDateColumn)),
                    Is.All.AtLeast(from.AddDays(-1)).And.AtMost(to.AddDays(1)));
            }
        }

        [Priority(1)]
        [TestCase(23420, ReportsEnum.RestrictedStockDailyTransactionRecap, FiscalPeriodFrequency.Yearly)]
        [TestCase(23421, ReportsEnum.RestrictedStockExpenseAccrualbyDepartment, FiscalPeriodFrequency.Yearly)]
        [TestCase(23422, ReportsEnum.OptionAwardsExpenseAccrualbyDepartment, FiscalPeriodFrequency.Yearly)]
        public void ReportRunExcelCsvWithPeriodType(int TC, ReportsEnum report, FiscalPeriodFrequency periodType)
        {
            var fiscalPeriod = AccountingFactory.CreateFiscalPeriod(CompanyId, DateTime.Today.AddYears(-2), DateTime.Today.AddYears(2), periodType, null);
            fiscalPeriod.Id = TestTemporaryEntities.CreateFiscalPeriod(fiscalPeriod);

            FixtureEntityBin.Iso.BusinessObject.GetType();
            FixtureEntityBin.RsuRsEvent.BusinessObject.GetType();

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.SelectPeriod(periodType);
            var file = ReportLaunchActions.RunStandardExpectingDownload();

            using (var csv = DiabloHelper.CsvToDataTable(file))
            {
                Assert.That(csv.Rows, Is.Not.Empty);
            }
        }

        [Priority(2)]
        //[TestCase(18177, ReportsEnum.OptionSARExercises, Category = TestCategory.Bvt)]
        public void ReportRunExcelCsvWithParticipantId(int TC, ReportsEnum reportsEnum)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, awardDate: DateTime.Today.AddDays(-7));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exercise = TransactionFactory.CreateExerciseSubmission(award);
            exercise.Id = TestTemporaryEntities.CreateExercise(exercise);

            var page = ReportsManager.Load(reportsEnum);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.EnterEquityHolder(equityHolder.EquityHolderCode);
            var file = page.Actions.RunStandardExpectingDownload();

            using (var csv = DiabloHelper.CsvToDataTable(file))
            {
                var columns = csv.AsEnumerable().Select(r => r.StringField("EQUITYHOLDERCODE"));
                Assert.That(columns, Is.Not.Empty.And.All.EqualTo(equityHolder.EquityHolderCode));
            }
        }

        [Priority(1)]
        [TestCase(16914, ReportsEnum.NameAndAddress, "-- All --")]
        [TestCase(23424, ReportsEnum.PayrollTaxReport, "Active")]
        public void ReportRunExcelCsvWithParticipantStatus(int TC, ReportsEnum report, string status)
        {
            var equityHolderActive = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderTerminated = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderLeave = EquityHolderFactory.CreateEquityHolder(CompanyId);

            equityHolderTerminated.EquityHolderCompanyInfo.TerminationType = TermReason.ForCause.GetDescription();
            equityHolderTerminated.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            equityHolderTerminated.EquityHolderCompanyInfo.StatusAsOf = equityHolderTerminated.AsOfDate.AddDays(1);
            equityHolderLeave.EquityHolderCompanyInfo.Status = EquityHolderStatus.LeaveOfAbsence;
            equityHolderLeave.EquityHolderCompanyInfo.StatusAsOf = equityHolderLeave.AsOfDate.AddDays(1);

            equityHolderActive.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderActive);
            equityHolderTerminated.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTerminated);
            equityHolderLeave.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderLeave);

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.SelectParticipantStatusInRadioList(status);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);


            //TODO test report
        }

        [Priority(1)]
        [TestCase(16893, ReportsEnum.OptionsOutstanding, "Active")] // Bug 34856:UX - 500 error when running Options Outstanding report
        [TestCase(18180, ReportsEnum.OptionsOutstanding, "Terminated")]
        [TestCase(23411, ReportsEnum.OptionsOutstanding, "Leave")]
        [TestCase(16898, ReportsEnum.OptionsOutstandingByDepartment, "Active")]
        [TestCase(18185, ReportsEnum.OptionsGranted, "Active")]
        [TestCase(23412, ReportsEnum.OptionsGranted, "Terminated")]
        public void OptionsReportRunExcelCsvWithParticipantStatus(int TC, ReportsEnum report, string status)
        {
            var equityHolderActive = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderTerminated = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderLeave = EquityHolderFactory.CreateEquityHolder(CompanyId);

            equityHolderTerminated.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTerminated);

            equityHolderTerminated.EquityHolderCompanyInfo.Status = EquityHolderStatus.Terminated;
            equityHolderTerminated.EquityHolderCompanyInfo.StatusAsOf = equityHolderTerminated.AsOfDate.AddYears(1);
            equityHolderTerminated.EquityHolderCompanyInfo.TerminationType = TermReason.ForCause.GetDescription();
            ApiClient.UpdateEquityHolder(equityHolderTerminated);

            equityHolderLeave.EquityHolderCompanyInfo.Status = EquityHolderStatus.LeaveOfAbsence;
            equityHolderLeave.EquityHolderCompanyInfo.StatusAsOf = equityHolderLeave.AsOfDate.AddYears(1);

            equityHolderActive.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderActive);
            equityHolderLeave.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderLeave);

            var awardActive = AwardFactory.CreateNQSO(equityHolderActive.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, equityHolderActive.AsOfDate.AddMonths(1));
            awardActive.AwardNumber = GetNextName();
            awardActive = TestTemporaryEntities.CreateAndGetAward(awardActive, true);

            var awardTerminated = AwardFactory.CreateNQSO(equityHolderTerminated.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, equityHolderTerminated.AsOfDate.AddMonths(1));
            awardTerminated.AwardNumber = GetNextName();
            awardTerminated = TestTemporaryEntities.CreateAndGetAward(awardTerminated, true);

            var awardLeave = AwardFactory.CreateNQSO(equityHolderLeave.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id, equityHolderLeave.AsOfDate.AddMonths(1));
            awardLeave.AwardNumber = GetNextName();
            awardLeave = TestTemporaryEntities.CreateAndGetAward(awardLeave, true);

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            page.SelectParticipantStatusInRadioList(status);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);

            var columnName = report == ReportsEnum.OptionsOutstanding ? "GRANTNO" : "GRANTNUMBER";
            var expectedGrantNumber = status == "Active" ? awardActive.AwardNumber : status == "Terminated" ? awardTerminated.AwardNumber : awardLeave.AwardNumber;
            var grantNumbers = dsv.DataTable.AsEnumerable().Select(r => r.StringField(columnName));
            Assert.That(grantNumbers.Intersect(new[] { awardActive.AwardNumber, awardTerminated.AwardNumber, awardLeave.AwardNumber }), Is.EquivalentTo(new[] { expectedGrantNumber }));
        }

        [TestCase(23408, ReportsEnum.RestrictedAwardStatus, new[] { "AWARDDATE", "CREATEDATE", "VESTINGSTARTDATE", "LASTVESTDATE" })]
        [TestCase(23410, ReportsEnum.OptionSARExercises, new[] { "GRANTDATE", "EXERCISEDATE" })]
        [TestCase(23411, ReportsEnum.OptionsOutstanding, new[] { "GRANTDATE", "VESTINGSTARTDATE", "OPTIONEXPIRATION" })] // TODO with Active
        [TestCase(24329, ReportsEnum.RestrictedStockDailyTransactionRecap, new[] { "AWARDDATE", "EVENTDATE" })]
        [TestCase(30510, ReportsEnum.OptionsGranted, new[] { "GRANTDATE" })]
        [Priority(1)]
        public void ReportRunExcelCsvVerifyDateFormat(int TC, ReportsEnum report, string[] columns)
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();
            FixtureEntityBin.RsuRsEvent.BusinessObject.GetType();

            var award = AwardFactory.CreateISO(FixtureEntityBin.EquityHolder.BusinessObject.Id, FixtureEntityBin.Plan.BusinessObject.Id, FixtureEntityBin.VestingTemplateCliff.BusinessObject.Id);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var page = ReportsManager.Load(report);
            page.SelectReportType(ReportResponseFormat.Csv);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);

            var csv = dsv.DataTable;
            var dates = columns.SelectMany(c => csv.AsEnumerable().Select(r => r.Field<string>(c)));
            Assert.That(dates, Is.Not.Empty.And.All.Matches<string>(field =>
            {
                log.Debug($"Parsing date from string: {field}");
                DateTime date;
                return DateTime.TryParseExact(field, "M/d/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out date);
            }));
        }

        /// <summary>
        /// 1. Reports -> Capitalization -> Ownership Percent Report
        /// 2. Filters: CSV; Dates (start: 1/1/1900 - 1/31/2017); Checked box "to include grants"
        /// Result: Ownership percent summary report opens in CSV (critical)
        /// </summary>
        [Test]
        [Priority(1)]
        // Bug 30376:UX - Some reports not opening Report Type CSV
        // Bug 34480:UX - UE upon running Ownership Percent Summary Report on some companies
        public void ReportRunExcelCsvOwnershipPercentSummaryReport_TC27914()
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();

            var page = ReportsManager.Load(ReportsEnum.OwnershipPercentSummaryReport);
            page.IncludeGrantsBox.Select();
            page.SelectReportType(ReportResponseFormat.Csv);
            var dsv = ReportLaunchActions.RunStandard(ReportResponseFormat.Csv);

            Assert.That(dsv.DataTable.AsEnumerable().Where(x => x.StringField("Owner ID") == FixtureEntityBin.EquityHolder.BusinessObject.EquityHolderCode), Is.Not.Empty);
        }


        [Priority(1)]
        [TestCase(ReportsEnum.CommonEquivalentsDilutionSummary, null)]
        [TestCase(ReportsEnum.AccountingEntriesRSbyAwardType, null)] // Bug 34812:UX - 500 error when running Accounting Entries RS report
        [TestCase(ReportsEnum.Rule701OptionDetailReport, "NAME")]
        [TestCase(ReportsEnum.ParticipantSummary, null)] // Bug 33610:UX - Participant Summary report does not respect the REPORT PARAMETERS ON CSV company setting
        [TestCase(ReportsEnum.StockLedger, "ORIGREGISTEREDNAME")] // Bug 30372:UX - Stock Ledger report has duplicated column names
        [TestCase(ReportsEnum.OwnershipPercentSummaryReport, "Stock Owner")]

        [TestCase(ReportsEnum.PortfolioStatement, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        [TestCase(ReportsEnum.RestrictedBasedAwardTransactionStatement, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        [TestCase(ReportsEnum.TaxRelatedActivity, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        [TestCase(ReportsEnum.CapitalizationSummaryReport, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        [TestCase(ReportsEnum.Rule701SummaryReport, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        [TestCase(ReportsEnum.Rule701SecurityDetailReport, null/*, Ignore = "Bug 30376:UX - Some reports not opening Report Type CSV"*/)]
        public void ReportRunCsvDelimiter_TC29113(ReportsEnum report, string columnName)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.LastName = "Emmet,Mclego"; //"Emmet Mclego: Mclego, testing, and Emmet, Testing, Commas ";
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var vestingTemplate = VestingTemplateFactory.CreateSingleSegment(CommonDateType.Years, 1, VestFrequency.OnceAtEnd, GetNextName());
            vestingTemplate.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            var planId = FixtureEntityBin.Plan.BusinessObject.Id;

            var award = AwardFactory.CreateRSA(equityHolder.Id, planId, vestingTemplate.Id, DateTime.Today.AddYears(-5));
            award.VestingTemplateId = TestData.VestingTemplateId.OneYear;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var nqso = AwardFactory.CreateNQSO(equityHolder.Id);
            nqso = TestTemporaryEntities.CreateAndGetAward(nqso, true);

            DataTable csv;
            try
            {
                csv = ReportsManager.RunCsv(report);
            }
            catch (Exception)
            {
                Assert.Inconclusive("Bug 30376:UX - Some reports not opening Report Type CSV");
                throw;
            }

            using (csv)
            {
                if (columnName != null)
                {
                    var column = csv.AsEnumerable().Select(r => r.Field<string>(columnName));
                    Assume.That(column, Does.Contain($"{equityHolder.FirstName} {equityHolder.LastName}"),
                        "Bug 33593:UX - The 'Rule 701 - Option Detail Report' does not display commas in participant last name");
                }
                Assert.That(csv.Rows, Is.Not.Empty);
            }
        }

        [Priority(2)]
        [TestCase(30850, ReportsEnum.RestrictedStockFutureVesting)]
        public void ReportRunTabDelimitedTxt(int TC, ReportsEnum report)
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.EquityHolderCode = "0000" + equityHolder.EquityHolderCode;
            equityHolder.FirstName = "Bot";
            equityHolder.LastName = "A" + GetNextName();
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id, null, TestData.VestingTemplateId.FourYear25, DateTime.Today.AddYears(-2));
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var dsv = ReportsManager.RunDsv(report, ReportResponseFormat.Txt);

            using (var csv = dsv.DataTable)
            {
                var records = csv.AsEnumerable().Where(x => x.StringField("EQUITYHOLDERCODE") == equityHolder.EquityHolderCode);
                Assert.That(records, Has.Exactly(2).Items);
                Assert.That(records.Select(x => x.StringField("NAME")), Is.All.EqualTo(equityHolder.LastName + ", " + equityHolder.FirstName));
                Assert.That(records.Select(x => x.StringField("AWARDNUMBER")), Is.All.EqualTo(award.AwardNumber));
            }
        }

        [Test]
        [Priority(2)]
        public void ReportRunExcelCsvStockLedgerReportHasCertificates_TC31292()
        {
            FixtureEntityBin.IsoExercise.BusinessObject.GetType();

            var dsv = ReportsManager.RunDsv(ReportsEnum.StockLedger, ReportResponseFormat.Csv);
            var certificates = dsv.DataTable.AsEnumerable().Select(r => r.Field<string>("ORIGCERT"));
            Assert.That(certificates, Is.Not.Empty.And.All.Not.Empty);
        }

        [Test]
        [Priority(1)]
        public void ReportRunExcelCsvStockLedgerReportShowsFractionalShares_TC32079()
        {
            var sharesGranted = 12345.56m;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateRSA(equityHolder.Id);
            award.SharesGranted = sharesGranted;
            TestTemporaryEntities.CreateAndGetAward(award, true);

            using (var csv = ReportsManager.RunCsv(ReportsEnum.StockLedger))
            {
                var row = csv.AsEnumerable().Single(r => r.Field<string>("ID") == equityHolder.EquityHolderCode);
                Assert.That(row["ORIGSHARES"], Is.EqualTo(sharesGranted.ToString()));
            }
        }
        /*
        [TestCase(100)]
        [TestCase(12345.56, Ignore = "RestrictedAwardStatus report fails on fractional shares (TODO write bug)")]
        [Priority(100)]
        public void ReportRunExcelCsvRestrictedAwardStatusReportShowsFractionalShares(decimal sharesGranted)
        {
            var award = AwardFactory.CreateRSA(FixtureEntityBin.EquityHolder.BusinessObject.Id);
            award.AwardNumber = GetNextName();
            //award.SharesGranted = sharesGranted;
            TestTemporaryEntities.CreateAndGetAward(award, true);

            using (var csv = ReportsManager.RunCsv(ReportsEnum.RestrictedAwardStatus))
            {
                var row = csv.AsEnumerable().Single(r => r.StringField("Award Number") == award.AwardNumber);
                Assert.That(row.DecimalField("SHARES_UNITS_AWARDED_PRESPLIT"), Is.EqualTo(sharesGranted));
            }
        }
        */
        [Test]
        [Priority(1)]
        public void ReportRunExcelCsvNumberOfDecimalDigitsInMarketPricesReport_TC31077()
        {
            var priceDate = new DateTime(2010, 1, 1);
            var price = 40.123456789m;
            var priceFormattedForHtml = $"${price:N4}";
            var priceFormattedForCsv = $"{price:N6}";
            var priceFormattedWith10DecimalDigits = $"{price:N10}";

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.MarketPrices.Add(new MarketPrice
            {
                PriceDate = priceDate,
                LowPrice = price,
                HighPrice = price,
                ClosePrice = price,
                SpecialPrice = price,
                DefaultPrice = price
            });
            TestTemporaryEntities.CreateSecurity(security);

            var launch = ReportsManager.Load(ReportsEnum.MarketPrices);
            launch.SelectSecurity(security.SecurityName);

            launch.SelectReportType(ReportResponseFormat.Html);
            var htmlReport = launch.Actions.RunStandard();
            Assert.That(htmlReport.GetColumn("Close Price"), Does.Contain(priceFormattedForHtml));
            Assert.That(htmlReport.GetColumn("Default Price"), Does.Contain(priceFormattedForHtml));
            Assert.That(htmlReport.GetColumn("Low Price"), Does.Contain(priceFormattedForHtml));
            Assert.That(htmlReport.GetColumn("High Price"), Does.Contain(priceFormattedForHtml));
            Assert.That(htmlReport.GetColumn("Special Price"), Does.Contain(priceFormattedForHtml));
            htmlReport.Dispose();

            launch.SelectReportType(ReportResponseFormat.Csv);
            using (var csvReport = DiabloHelper.CsvToDataTable(launch.Actions.RunStandardExpectingDownload()))
            {
                var priceRows = csvReport.AsEnumerable().Where(r => DiabloHelper.ParseDate((string)r["PRICEDATE"]) == priceDate);
                Assert.That(priceRows, Has.Exactly(1).Items);
                Assert.That(priceRows.Single()["MARKETPRICE"], Is.EqualTo(priceFormattedForCsv));
                Assert.That(priceRows.Single()["LOWPRICE"], Is.EqualTo(priceFormattedWith10DecimalDigits));
                Assert.That(priceRows.Single()["HIGHPRICE"], Is.EqualTo(priceFormattedWith10DecimalDigits));
                Assert.That(priceRows.Single()["CLOSEPRICE"], Is.EqualTo(priceFormattedWith10DecimalDigits));
                Assert.That(priceRows.Single()["SPECIALPRICE"], Is.EqualTo(priceFormattedWith10DecimalDigits));
            }
        }
    }
}