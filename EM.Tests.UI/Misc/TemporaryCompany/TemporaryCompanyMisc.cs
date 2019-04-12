using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Reports.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Exceptions;
using EM.Tests.UI.Model.Diablo.Reports.ReportLaunch;
using EM.Tests.UI.TestBase;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using NUnit.Framework;
using OpenQA.Selenium.Support.UI;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using EM.BusinessLogic.Dividends.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.BusinessLogic.Common.Enums;
using EM.BusinessLogic.Awards.Helpers;
using Oracle.ManagedDataAccess.Client;
using System.Diagnostics;
using EM.Tests.UI.Model.Extensions;
using EM.BusinessLogic.Enums;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class TemporaryCompanyMisc : BaseDiabloTempCompanyTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplateOneMonth;
        private VestingTemplate vestingTemplateOneYear;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            vestingTemplateOneMonth = VestingTemplateFactory.CreateOneMonth("One Month");
            vestingTemplateOneMonth.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplateOneMonth);

            vestingTemplateOneYear = VestingTemplateFactory.CreateSingleSegment(CommonDateType.Years, 1, VestFrequency.OnceAtEnd, GetNextName());
            vestingTemplateOneYear.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplateOneYear);
        }

        [SetUp]
        public void SetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddYears(1), 366 * 6, 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [IncludeBrowser(Browser.Chrome)]
        [TestCase("None")]
        [TestCase("Include on Top")]
        [TestCase("Include on Bottom")]
        [Priority(4)]
        public void ReportParametersOnCsv_TC22250(string reportParametersOnCsv)
        {
            CompanyGeneral.Load();
            CompanyGeneral.SelectReportParametersOnCsv(reportParametersOnCsv);
            CompanyActions.SaveAndExit();

            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, vestingTemplateOneMonth.Id);
            award.AwardNumber = GetNextName();
            award = ApiClient.CreateAndGetAward(award, true);

            var reportLaunchPage = ReportsManager.Load(ReportsEnum.OptionGrantsFairValuebyPlan);
            reportLaunchPage.SelectReportType(ReportResponseFormat.Csv);
            var reportFileName = reportLaunchPage.Actions.RunStandardExpectingDownload();
            var csv = DiabloHelper.CsvFromFile(reportFileName);

            var headerRowIndex = csv.FindIndex(r => r.Contains("GRANTNUMBER") && r.Contains("GRANTDATE") && r.Contains("FAIRVALUE") && r.Contains("EQUITYHOLDERCODE"));
            var companyNameRowIndex = csv.FindIndex(r => r.SequenceEqual(new[] { "Report Company", CompanyName }));

            if (reportParametersOnCsv == "None")
            {
                Assert.That(companyNameRowIndex, Is.EqualTo(-1));
                Assert.That(headerRowIndex, Is.EqualTo(0));
            }
            else if (reportParametersOnCsv == "Include on Top")
            {
                Assert.That(companyNameRowIndex, Is.EqualTo(0));
                Assert.That(headerRowIndex, Is.GreaterThan(companyNameRowIndex));
            }
            else if (reportParametersOnCsv == "Include on Bottom")
            {
                Assert.That(headerRowIndex, Is.EqualTo(0));
                Assert.That(companyNameRowIndex, Is.GreaterThan(headerRowIndex));
            }
        }

        [Test]
        [Priority(1)]
        public void UncheckingReleaseForSettlement_TC30789()
        {
            // Create a grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, vestingTemplateOneMonth.Id, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = ApiClient.CreateAndGetAward(award, true);

            // Exercise it
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            var exerciseId = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            // Open the Order Details page and verify that Release For Settlement is checked
            var orderPage = new ExerciseOrderDetails(Driver, exerciseId, SecuredPage).Load();
            Assert.That(orderPage.ReleaseForSettlement.Selected);

            // Uncheck Release For Settlement and save
            orderPage.ReleaseForSettlement.Deselect();
            orderPage.Actions.Save();
            orderPage = TransactionDetailsTabBar.OrderDetails();
            // The checkbox should revert to checked
            Assert.That(orderPage.ReleaseForSettlement.Selected, Is.True);

            // Change Require SOA Release For Settlement in company settings
            CompanyBrokers.Load();
            CompanyBrokers.SaleRequireSOAReleaseForSettlement.Select();
            CompanyBrokers.NonSaleRequireSOAReleaseForSettlement.Select();
            CompanyActions.SaveAndExit();

            // Open Order Details again, uncheck Release For Settlement and save
            orderPage = new ExerciseOrderDetails(Driver, exerciseId, SecuredPage).Load();
            orderPage.ReleaseForSettlement.Deselect();
            orderPage.Actions.Save();
            orderPage = TransactionDetailsTabBar.OrderDetails();
            // Now the checkbox should remain unchecked
            Assert.That(orderPage.ReleaseForSettlement.Selected, Is.False);

            // Check Release For Settlement and save
            orderPage.ReleaseForSettlement.Select();
            orderPage.Actions.Save();
            orderPage = TransactionDetailsTabBar.OrderDetails();
            Assert.That(orderPage.ReleaseForSettlement.Selected, Is.True);
        }

        [Test]
        [Priority(1)]
        public void AdditionalTax_TC32082()
        {
            var hireDate = new DateTime(2010, 1, 1);
            var awardDate = DateTime.Now.AddDays(-7);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            var roundingRuleDefinition = plan.RoundingRuleDefinitions.Single(d => d.RoundingPurpose == "Restricted Awards Tax Payment: Withhold to Cover");
            roundingRuleDefinition.RoundingRule = RoundingRule.Up;
            roundingRuleDefinition.RoundingResidualTreatment = RoundingResidualTreatment.PlaceInTaxes;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Maine);
            taxItem.Name = GetNextName();
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(hireDate, 1.7777m);
            taxItem.Precision = 2;
            taxItem.RoundingRule = RoundingRule.Down;
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.Maine;
            equityHolder.ResidentialAddress.AsOfDate = hireDate;
            equityHolder.AsOfDate = hireDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with Withhold To Cover tax payment method
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 333;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process vesting
            var transactionPage = ProcessRsEventsPage.Load()
                .Process(award.AwardNumber, RsEventTypes.VestWithRelease)
                .OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);

            // Check the additional tax
            Assert.That(transactionPage.TaxItems, Has.One.Items);
            var expectedAdditionalTax = transactionPage.SharesWithheldForTaxesAsInt * transactionPage.SharesWithheldFmvOverrideAsInt - transactionPage.TaxItems.Single().RateAmountAsDecimal;
            Assert.That(expectedAdditionalTax, Is.Positive);
            var additionalTax = transactionPage.TaxItems.Sum(ti => ti.AdditionalTaxAsDecimal);
            Assert.That(additionalTax, Is.EqualTo(expectedAdditionalTax));
        }

        [Test]
        public void AdditionalTaxShouldUpdateWhenAnotherTaxIsDeleted()
        {
            const int fmv = 50;
            var hireDate = new DateTime(2010, 1, 1);
            var awardDate = DateTime.Now.AddDays(-7);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            var roundingRuleDefinition = plan.RoundingRuleDefinitions.Single(d => d.RoundingPurpose == "Restricted Awards Tax Payment: Withhold to Cover");
            roundingRuleDefinition.RoundingRule = RoundingRule.Up;
            roundingRuleDefinition.RoundingResidualTreatment = RoundingResidualTreatment.PlaceInTaxes;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a tax item
            var taxItem1 = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Maine);
            taxItem1.Name = GetNextName();
            taxItem1.ApplyTo = TaxAddressApplication.Residence;
            taxItem1.AddRate(hireDate, 1.7777m);
            taxItem1.Precision = 2;
            taxItem1.RoundingRule = RoundingRule.Down;
            taxItem1.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem1);

            // Create another tax item
            var taxItem2 = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Maine);
            taxItem2.Name = GetNextName();
            taxItem2.ApplyTo = TaxAddressApplication.Residence;
            taxItem2.AddRate(hireDate, 1.7777m);
            taxItem2.Precision = 2;
            taxItem2.RoundingRule = RoundingRule.Down;
            taxItem2.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem2);

            // Create a participant the tax item applies to
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.Maine;
            equityHolder.ResidentialAddress.AsOfDate = hireDate;
            equityHolder.AsOfDate = hireDate;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award with Withhold To Cover tax payment method
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 333;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process vesting
            var transactionPage = ProcessRsEventsPage.Load()
                .Process(award.AwardNumber, RsEventTypes.VestWithRelease)
                .OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);

            // Delete the tax item without the additional tax
            Assert.That(transactionPage.TaxItems, Has.Exactly(2).Items);
            Assert.That(transactionPage.TaxItems.Sum(ti => ti.AdditionalTaxAsDecimal), Is.Positive);
            var taxItemIndexToDelete = transactionPage.TaxItems[0].AdditionalTaxAsDecimal > 0 ? 1 : 0;
            transactionPage.TaxItems[taxItemIndexToDelete].Delete();

            // Check the new additional tax and the number of shares withheld
            var tax = transactionPage.TaxItems.Single();
            Assert.That(tax.CostAsDecimal, Is.EqualTo(tax.AdditionalTaxAsDecimal + tax.RateAmountAsDecimal));
            Assume.That(Math.Ceiling(tax.RateAmountAsDecimal / fmv), Is.EqualTo(transactionPage.SharesWithheldForTaxesAsInt), "Bug 36513: Additional Tax doesn't update when another tax is deleted");
        }

        [Test]
        [Priority(2)]
        public void ParticipantTaxWithholdingAdditionalTax_TC28135()
        {
            var taxItemName = GetNextName();
            var country = TestData.Country.UnitedStates;
            var state = TestData.State.NorthDakota;
            var awardDate = new DateTime(2018, 3, 15);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            var roundingRuleDefinition = plan.RoundingRuleDefinitions.Single(d => d.RoundingPurpose == "Restricted Awards Tax Payment: Withhold to Cover");
            roundingRuleDefinition.RoundingRule = RoundingRule.Up;
            roundingRuleDefinition.RoundingResidualTreatment = RoundingResidualTreatment.PlaceInTaxes;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.WithAddress(AddressType.Residential, country, state);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a tax item
            var taxItem = TaxItemFactory.CreateTaxItem(country, state, taxItemName);
            taxItem.ApplyTo = TaxAddressApplication.Residence;
            taxItem.AddRate(equityHolder.AsOfDate, 4.168787m);
            taxItem.Precision = 2;
            taxItem.Id = TestTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.SetAwardProcessingDefault(TransactionType.FullRSTax, ElectionMethod.WithholdToCover, AwardPaymentMethod.WithholdToCover, ShareElectionMethod.HoldRemaining);
            ApiClient.UpdateAward(award);

            // Process vesting
            var transactionPage = ProcessRsEventsPage.Load()
                .Process(award.AwardNumber, RsEventTypes.VestWithRelease)
                .OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
            var additionalTax = transactionPage.TaxItems.Sum(ti => ti.AdditionalTaxAsDecimal);
            var totalTaxesDue = transactionPage.TotalTaxesDueAsDecimal;
            Assert.That(additionalTax, Is.GreaterThan(0));

            // Check the tax amount in participant details
            var participantDetailsTax = new ParticipantDetailsTax(Driver, equityHolder.Id.ToString(), SecuredPage).Reload();
            var withheldTax = participantDetailsTax.TaxWithholdings.Where(x => x.TaxItem == taxItem.Name);
            Assert.That(withheldTax, Has.Exactly(1).Items);
            if (withheldTax.Single().YtdAmountAsDecimal == totalTaxesDue - additionalTax)
                Assert.Inconclusive("Bug 28135: UX - IS4102 Federal Supplemental tax total does not include additional tax");
            Assert.That(withheldTax.Single().YtdAmountAsDecimal, Is.EqualTo(totalTaxesDue));
        }

        [TestCase(AwardType.NQSO, "0.000000012345678901234567")]
        [TestCase(AwardType.NQSO, "0.00000012345678901234567")]
        public void ReportRunDisclosureOptionSummaryWithFractionalShares(AwardType awardType, string sharesGrantedAsString)
        {
            var sharesGranted = decimal.Parse(sharesGrantedAsString);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            new GrantManager(Driver, SecuredPage)
            {
                SharesGranted = sharesGrantedAsString,
                GrantPrice = "5",
                Plan = plan.PlanName,
                VestingTemplate = vestingTemplateOneMonth.ScheduleName,
                GrantDate = DiabloHelper.Date(DateTime.Today.AddYears(-1)),
                EquityHolderCode = equityHolder.EquityHolderCode
            }.CreateNqso();

            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectRow(0);
            GrantsList.Actions.ActivateSelectedPendingAndConfirm();

            var page = ReportsManager.Load(ReportsEnum.DisclosureOptionSummary);
            page.SelectPeriod(PeriodType.ExactDates);
            page.SelectPlan(plan.PlanName);
            page.SelectGrantType(awardType);
            ReportsLauncher launcher;
            try
            {
                launcher = ReportLaunchActions.RunStandard();
            }
            catch (Exception e) when (e is UnexpectedErrorException || e is LoadableComponentException)
            {
                Assert.Inconclusive("Bug 36684: Disclosure - Option Summary report fails with Unexpected Error when there is a grant with fractional shares");
                throw;
            }

            var sharesGrantedInReport = launcher.Data.AsEnumerable().First(r => r.StringField("Item") == "4) Shares granted during the period").DecimalField("Value");
            Assert.That(sharesGrantedInReport, Is.EqualTo(sharesGranted).Within(1e-8));
        }

        [Test]
        [Priority(1)]
        public void NoMissingLinesInStockLedgerReport_TC30515()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.SecurityName = GetNextName();
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseDates = Enumerable.Range(0, 100).Select(i => DateTime.SpecifyKind(DateTime.Today, DateTimeKind.Unspecified).AddYears(-1).AddDays(i));
            foreach (var date in exerciseDates)
            {
                var exercise = TransactionFactory.CreateExerciseSubmission(award);
                exercise.SharesToExercise = 1;
                exercise.ExerciseDate = date;
                exercise.ExerciseStatus = ExerciseStatus.Settled;
                ApiClient.SubmitNewExercise(exercise);
            }

            var page = ReportsManager.Load(ReportsEnum.StockLedger);
            page.SelectPeriod(PeriodType.ExactDates);
            page.SelectSecurity(security.SecurityName);
            var launcher = ReportLaunchActions.RunStandard();

            var issueDates = launcher.Data.AsEnumerable().Select(r => r.DateField("Date Issued"));
            Assert.That(issueDates, Is.EquivalentTo(exerciseDates));
        }

        [Test]
        [Priority(2)]
        public void ShowSupportChat_TC37731()
        {
            Db.Database.BS__EMS_COMPANIES.Single(x => x.COMPANYID == CompanyId).SHOWCHAT = "Y";
            Db.Database.SaveChanges();

            SecuredPage.Login(Username, Password, Role, CompanyName);
            DashboardPage.Load();

            NavBar.ExpandHelp().OpenSupport().StartChat().Dispose();
        }

        [Test]
        [Priority(2)]
        public void RunAccountingEntriesReportMultipleTimes_TC38052()
        {
            var reports = new[] {
                ReportsEnum.AccountingEntriesOptionsbyCountry,
                ReportsEnum.AccountingEntriesOptionsbyPlan,
                ReportsEnum.AccountingEntriesRSbyAwardType,
                ReportsEnum.AccountingEntriesRSbySubsidiary
            };

            foreach (var report in reports)
                for (int i = 0; i < 3; ++i)
                    ReportsManager.RunStandard(report).Dispose();
        }

        [Test]
        [Priority(1)]
        public void FilteringTransferSharesParticipantList_TC31110()
        {
            for (int i = 0; i < 150; ++i)
            {
                var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, "x" + GetNextName());
                equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            }
            var equityHolderSource = EquityHolderFactory.CreateEquityHolder(CompanyId, "a" + GetNextName());
            equityHolderSource.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderSource);
            var equityHolderTarget = EquityHolderFactory.CreateEquityHolder(CompanyId, "z" + GetNextName());
            equityHolderTarget.Id = TestTemporaryEntities.CreateEquityHolder(equityHolderTarget);

            var award = AwardFactory.CreateRSA(equityHolderSource.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ApiClient.ProcessAllRestrictedAwardEvents(TaxEventType.VestWithRelease, award.AwardNumber);

            SecurityTransactionsList.Load();
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, new[] { equityHolderSource.EquityHolderCode });
            SecurityTransactionsList.Grid.SelectRow(0);

            var transferPage = SecurityTransactionsListActions.TransferSelectedShares();
            transferPage.EnterTransferDate(DateTime.Today);
            transferPage.AddParticipantWithShares(equityHolderTarget.EquityHolderCode, award.SharesGranted);
            transferPage.Actions.ProcessSecurityTransfer();
        }

        [TestCase(false, DividendEquivalentType.Cash)]
        [TestCase(false, DividendEquivalentType.Stock)]
        [TestCase(true, DividendEquivalentType.Cash)]
        [TestCase(true, DividendEquivalentType.Stock)]
        public void DeuFractionalShares(bool isDividend, DividendEquivalentType payment)
        {
            var awardType = isDividend ? AwardType.RSA : AwardType.RSU;
            var amountPerUnit = 5.1m;
            var fmv = 18;
            var sharesGranted = StaticRandom.GetDecimal(50, 200);
            var expectedCashValue = sharesGranted * amountPerUnit;
            var expectedDeShares = expectedCashValue / fmv;
            var awardDate = DateTime.Today.AddMonths(-18);
            var divDate = awardDate.AddMonths(1);
            var dividendName = GetNextName();

            // Change the DEU precision setting
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(6);
            CompanyActions.SaveAndExit();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var vestingTemplateFourYears = VestingTemplateFactory.CreateSingleSegment(BusinessLogic.Common.Enums.CommonDateType.Years, 4, VestFrequency.Periodically);
            vestingTemplateFourYears.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplateFourYears);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateFourYears.Id, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            if (awardType == AwardType.RSU)
                ((RSU)award).DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Change the vesting schedule to 4 equal (fractional) tranches
            var vestingSegments = award.VestingSchedules.Last().VestingSegments;
            foreach (var vestingSegment in vestingSegments)
                vestingSegment.Shares = sharesGranted / 4;
            ApiClient.UpdateAward(award);
            ApiClient.ModifyVestingSegments(award.AwardType, award.Id, vestingSegments);

            // Create a dividend or a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendName);
            NewDividend.EnterRecordDate(divDate);
            NewDividend.EnterPamentIssueDate(divDate);
            if (isDividend)
            {
                NewDividend.TypeDividend.Select();
                NewDividend.EnterDeclarationDate(divDate);
                NewDividend.AppliesToGrant.Select();
                NewDividend.SelectGrantType(awardType);
                NewDividend.SelectPlan(plan.PlanName);
                NewDividend.SelectPaymentMethod(payment);
                if (payment == DividendEquivalentType.Stock)
                {
                    NewDividend.EnterTaxableCompFMV(fmv);
                    NewDividend.SelectRounding(RoundingRule.Standard54);
                    NewDividend.CalculationPriceFmvForPurchaseDate.Select();
                    NewDividend.EnterFmvForRecordDate(fmv);
                }
                NewDividend.SelectCalculationMethod(CalculationMethod.CashPerShare);
                NewDividend.EnterCashAmount(amountPerUnit);
            }
            else
            {
                NewDividend.TypeDeu.Select();
                NewDividend.SelectDeuPaymentMethod(payment);
                if (payment == DividendEquivalentType.Stock)
                {
                    NewDividend.EnterAmount(amountPerUnit);
                    NewDividend.EnterFmvForExerciseDate(fmv);
                }
                else
                {
                    NewDividend.EnterCashPaymentAmountPerUnit(amountPerUnit);
                }
                NewDividend.SelectDeuPlan(plan.PlanName);
            }

            // Open the preview page and check the values measured in shares
            var dividentPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            if (payment == DividendEquivalentType.Cash)
                Assert.That(dividentPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted).Within(0.001));
            else
                Assert.That(dividentPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted).Within(0.001));
            Assert.That(dividentPreviewPage.Grid.Count, Is.EqualTo(1));
            var gridRow = dividentPreviewPage.Grid.GetData().Rows[0];
            Assert.That(gridRow.DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001));
            decimal actualDeShares = 0m;
            if (payment == DividendEquivalentType.Stock)
            {
                actualDeShares = dividentPreviewPage.TotalDivDeSharesOrUnitsAsDecimal;
                Assume.That(actualDeShares, Is.EqualTo(expectedDeShares).Within(0.001), "User Story 35719: IS4954: UX - Fractional Shares");
                if (isDividend)
                {
                    Assume.That(gridRow.DecimalField(NewDividendPreview.Column.SharesPaid), Is.EqualTo(expectedDeShares).Within(0.001), "User Story 35719: IS4954: UX - Fractional Shares");
                }
                else
                {
                    Assert.That(gridRow.DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(expectedDeShares).Within(0.001));
                }
            }

            // Process the dividend/DEU
            dividentPreviewPage.ProcessAll();

            // Process Vest with Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Check the values on the dividend summary page
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));
            Assert.That(DividendsAndDeusSummary.Grid.GetData().Rows[0].DecimalField(DividendsAndDeusSummary.Column.UnderlyingSharesHeld), Is.EqualTo(sharesGranted).Within(0.001));
            if (!isDividend && payment == DividendEquivalentType.Stock)
                Assert.That(DividendsAndDeusSummary.Grid.GetData().Rows[0].DecimalField(DividendsAndDeusSummary.Column.TotalSharesPaid), Is.EqualTo(expectedDeShares).Within(0.001));

            // Check the values in the dividend details
            var dividendDetailPage = DividendsAndDeusSummary.OpenFirst();
            gridRow = dividentPreviewPage.Grid.GetData().Rows[0];
            Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001));
            if (payment == DividendEquivalentType.Stock)
            {
                Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.DivDeShares), Is.EqualTo(expectedDeShares).Within(0.001));
                if (!isDividend)
                {
                    Assume.That(gridRow.DecimalField(DividendDEUDetail.Column.VestedDeShares), Is.EqualTo(actualDeShares / 4).Within(0.001), "User Story 35719: IS4954: UX - Fractional Shares");
                    Assume.That(gridRow.DecimalField(DividendDEUDetail.Column.UnvestedDeShares), Is.EqualTo(actualDeShares * 3 / 4).Within(0.001), "User Story 35719: IS4954: UX - Fractional Shares");
                }
            }

            if (!isDividend)
            {
                // Open the Transactions tab in the award details
                var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
                if (payment == DividendEquivalentType.Stock)
                {
                    var taxableEventRow = awardTransactionsPage.TaxableEventsGrid.GetData().Rows[0];
                    Assume.That(taxableEventRow.DecimalField("DE Shares Taxed"), Is.EqualTo(actualDeShares / 4).Within(0.001), "Bug 38808: Fractional dividend equivalents get rounded when processing Vest with Release");
                }

                var dividendRow = awardTransactionsPage.DividendEquivalentsGrid.GetData().Rows[0];
                Assert.That(dividendRow.DecimalField("Unvested Award Shares on Record Date"), Is.EqualTo(sharesGranted).Within(0.001));
                if (payment == DividendEquivalentType.Stock)
                {
                    Assert.That(dividendRow.DecimalField("Shares Awarded"), Is.EqualTo(expectedDeShares).Within(0.001));
                }

                // Open the transaction details
                var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
                Assume.That(transactionPage.DeShares, Is.EqualTo(actualDeShares / 4).Within(0.001), "Bug 38808: Fractional dividend equivalents get rounded when processing Vest with Release");
            }
        }

        [Test]
        public void FractionalDeuCancellation()
        {
            var amountPerUnit = 16.7m;
            var fmv = 32;
            var sharesGranted = StaticRandom.GetDecimal(50, 200);
            var expectedCashValue = sharesGranted * amountPerUnit;
            var expectedDeShares = expectedCashValue / fmv;
            var awardDate = DateTime.Today.AddMonths(-18);
            var divDate = awardDate.AddMonths(1);
            var terminationDate = awardDate.AddMonths(2);
            var dividendName = GetNextName();

            // Change the DEU precision setting
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(6);
            CompanyActions.SaveAndExit();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a vesting template
            var vestingTemplateOneYear = VestingTemplateFactory.CreateSingleSegment(BusinessLogic.Common.Enums.CommonDateType.Years, 1, VestFrequency.OnceAtEnd);
            vestingTemplateOneYear.Id = TestTemporaryEntities.CreateVestingTemplate(vestingTemplateOneYear);

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, vestingTemplateOneYear.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            NewDividend.Reload();
            NewDividend.EnterIdentifier(dividendName);
            NewDividend.EnterRecordDate(divDate);
            NewDividend.EnterPamentIssueDate(divDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuPaymentMethod(DividendEquivalentType.Stock);
            NewDividend.EnterAmount(amountPerUnit);
            NewDividend.EnterFmvForExerciseDate(fmv);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Process the dividend/DEU
            var dividentPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividentPreviewPage.ProcessAll();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.ForCause);

            // Open the Transactions tab in the award details
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var dividendRow = awardTransactionsPage.DividendEquivalentsGrid.GetData().Rows[0];
            Assert.That(dividendRow.DecimalField("Shares Awarded"), Is.EqualTo(expectedDeShares).Within(1e-6));
            Assert.That(dividendRow.DecimalField("DE Shares Cancelled"), Is.EqualTo(expectedDeShares).Within(1e-6));

            // Open the Cancellations tab in the award details
            var awardCancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(awardCancellationsPage.Items.Single().DeSharesCancelled, Is.EqualTo(expectedDeShares).Within(1e-6));

            // Open DEU Detail
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            var dividendDetailPage = DividendsAndDeusSummary.OpenFirst();
            Assert.That(dividentPreviewPage.Grid.GetColumnOfDecimals(DividendDEUDetail.Column.CancelledDeShares).Single(), Is.EqualTo(expectedDeShares).Within(1e-6));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSUM)]
        [Priority(2)]
        public void AddServicePeriodOverrideRecognizingExpenseFromAsofDate_TC37604(AwardType awardType)
        {
            var awardDate = DateTime.SpecifyKind(DateTime.Today.AddYears(-1), DateTimeKind.Unspecified);
            var spoAsOfDate = awardDate.AddMonths(1);
            var spoEndDate = awardDate.AddYears(1).AddMonths(2);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateOneYear.Id, null, awardDate);
            if (awardType.IsOptionGrant())
                ((IStockOption)award).GrantPrice = 1;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var reportPage = ReportsManager.Load(ReportsEnum.AllAwardsExpenseAccrualbySubsidiary);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            reportPage.EnterReportFromDate(awardDate.AddYears(-10));
            reportPage.EnterReportToDate(spoAsOfDate.AddDays(-1));
            reportPage.SelectPeriod(PeriodType.ExactDates);
            reportPage.SelectPlan(plan.PlanName);
            reportPage.SelectGrantType(awardType.StripPerformanceAwardType());
            DateTime spoExpectedBeginDate;
            using (var csv = DiabloHelper.CsvToDataTable(ReportLaunchActions.RunStandardExpectingDownload()))
            {
                var currentExpense = csv.AsEnumerable().Single().DecimalField("CURRENTEXPENSE");
                var unamortizedExpense = csv.AsEnumerable().Single().DecimalField("UNAMORTIZEDEXPENSE");
                var daysRemaining = (spoEndDate - spoAsOfDate).TotalDays - 1;
                var daysPassed = (int)Math.Truncate((decimal)daysRemaining * currentExpense / unamortizedExpense);
                spoExpectedBeginDate = spoAsOfDate.AddDays(-daysPassed);
            }

            /*for (int i = 0; i < 500; ++i)
            {
                var expense = Db.Database.Database.SqlQuery<decimal>(
                    "select F_EMS_EXPENSE_TODATE(:in_awardid, :in_awardtype, :in_asofdate, 'Y') from dual",
                    new OracleParameter("in_awardid", award.Id),
                    new OracleParameter("in_awardtype", awardType.IsOptionGrant() ? "O" : "R"),
                    new OracleParameter("in_asofdate", awardDate.AddDays(i))).FirstOrDefault();

                Debug.WriteLine($"--- {i} --- {expense}");
            }*/

            var overridesPage = new GrantDetailsOverrides(Driver, awardType, award.Id, SecuredPage).Load();
            overridesPage.EnterServicePeriodAsOfDate(spoAsOfDate);
            overridesPage.EnterServicePeriodEnd(DiabloHelper.Date(spoEndDate));
            Assert.That(overridesPage.ServicePeriodStartEnabled, Is.True);
            overridesPage.CheckRecognize(true);
            Assert.That(overridesPage.ServicePeriodStartEnabled, Is.False);
            overridesPage.AddServicePeriodOverride();

            var row = overridesPage.ServicePeriodGrid.GetData().Rows[0];
            Assert.That(row.DateField("As of Date"), Is.EqualTo(spoAsOfDate));
            Assert.That(row.StringField("Service Period Begin Date"), Is.Empty);
            Assert.That(row.DateField("Service Period End Date"), Is.EqualTo(spoEndDate));
            Assert.That(row.BooleanField("Recognize Unamortized Expense Straightline from the As of Date"), Is.True);

            new GrantDetailsActions(Driver).SaveAndExit();
            overridesPage.Reload();

            row = overridesPage.ServicePeriodGrid.GetData().Rows[0];
            Assert.That(row.DateField("As of Date"), Is.EqualTo(spoAsOfDate));
            Assert.That(row.DateField("Service Period Begin Date"), Is.EqualTo(spoExpectedBeginDate));
            Assert.That(row.DateField("Service Period End Date"), Is.EqualTo(spoEndDate));
            Assert.That(row.BooleanField("Recognize Unamortized Expense Straightline from the As of Date"), Is.True);

            reportPage = ReportsManager.Load(ReportsEnum.AwardDetail);
            reportPage.SelectReportType(ReportResponseFormat.Csv);
            reportPage.AddGrantNumberToFilter(award.AwardNumber);
            using (var csv = DiabloHelper.CsvToDataTable(ReportLaunchActions.RunStandardExpectingDownload()))
            {
                var rows = csv.AsEnumerable();
                Assert.Multiple(() =>
                {
                    Assert.That(rows.Single(r => r.StringField("PARAMNAME") == "Award Number").StringField("PARAMVALUE"), Does.StartWith(award.AwardNumber), "Award Number");
                    var servicePeriodOverrideRow = rows.Last(r => r.StringField("CATEGORY") == "SERVICE PERIOD OVERRIDE");
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMNAME"), Is.EqualTo(spoAsOfDate));
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMVALUE"), Is.EqualTo(spoExpectedBeginDate));
                    Assert.That(servicePeriodOverrideRow.DateField("PARAMVALUE2"), Is.EqualTo(spoEndDate));
                });
            }
        }

        [Test]
        [Priority(2)]
        public void SaveCompanySettingsWhenPasswordSetToNeverExpire_TC38326()
        {
            Db.Database.Database.ExecuteSqlCommand("UPDATE BS__EMS_COMPANY SET OVERRIDEEXPIREFTPPASSWORD = 'Y' WHERE COMPANYID = :companyid", CompanyId);
            Db.Database.Database.ExecuteSqlCommand("UPDATE EMS_COMPANY_EXTENDED SET NETSUITECASENUMBER = 'SC134367' WHERE COMPANYID = :companyid", CompanyId);
            Db.Database.SaveChanges();

            CompanyGeneral.Reload();
            CompanyGeneral.Actions.Save();
        }
    }
}
