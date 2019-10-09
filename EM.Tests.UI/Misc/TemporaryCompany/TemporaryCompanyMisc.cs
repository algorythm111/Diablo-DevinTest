using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Enums;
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
using System.Diagnostics;
using EM.BusinessLogic.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using EM.Tests.Core.Db;

namespace EM.Tests.UI.Misc.TemporaryCompany
{
    public class TemporaryCompanyMisc : BaseDiabloTempCompanyTest
    {
        private Security security;

        [SetUp]
        public void SetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddYears(1), 366 * 6, 50);
            security.Id = TestTemporaryEntities.CreateSecurity(security);
        }

        [Test]
        [Priority(1)]
        public void UncheckingReleaseForSettlement_TC30789()
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, DateTime.Today.AddYears(-1));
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

        [TestCase(true, true, AwardPaymentMethod.SellToCover)]
        [TestCase(true, false, AwardPaymentMethod.SellToCover)]
        [TestCase(false, true, AwardPaymentMethod.SellToCover)]
        [TestCase(false, false, AwardPaymentMethod.SellToCover)]
        [TestCase(true, true, AwardPaymentMethod.WithholdToCover)]
        [TestCase(true, false, AwardPaymentMethod.CashCheck)]
        [TestCase(false, true, AwardPaymentMethod.FromAccount)]
        [TestCase(false, false, AwardPaymentMethod.PayrollWithholding)]
        public void SaveAsSettledShouldBeDisabledIfReleaseForSettlementRequired(bool requireForSale, bool requireForNonSale, AwardPaymentMethod awardPaymentMethod)
        {
            var expectedSaveAsSettledEnabled =
                awardPaymentMethod == AwardPaymentMethod.SellToCover || awardPaymentMethod == AwardPaymentMethod.SellAll || awardPaymentMethod == AwardPaymentMethod.FromSaleProceeds
                    ? !requireForSale : !requireForNonSale;

            CompanyBrokers.Load();
            CompanyBrokers.SaleRequireSOAReleaseForSettlement.SetSelect(requireForSale);
            CompanyBrokers.NonSaleRequireSOAReleaseForSettlement.SetSelect(requireForNonSale);
            CompanyActions.SaveAndExit();

            var award = AwardFactory.CreateNQSO(FixtureEntityBin.EquityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.AwardPaymentMethod = awardPaymentMethod;
            exerciseSubmission.SalePrice = 50;
            var exerciseId = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var transactionDetails = new TransactionDetails(Driver, exerciseId, TransactionDetails.TransactionDetailsType.Detail, SecuredPage).Load();
            Assume.That(transactionDetails.Actions.Load().SaveAsSettledEnabled, Is.EqualTo(expectedSaveAsSettledEnabled),
                "Bug 46682: \"Save As Settled\" is enabled for an exercise that requires Release for Settlement and has not been released");

            transactionDetails.Actions.Save();
            Assert.That(transactionDetails.Actions.Load().SaveAsSettledEnabled, Is.EqualTo(expectedSaveAsSettledEnabled));

            var orderPage = TransactionDetailsTabBar.OrderDetails();
            orderPage.ReleaseForSettlement.Select();
            orderPage.Actions.Save();
            Assert.That(orderPage.Actions.Load().SaveAsSettledEnabled, Is.True);

            orderPage.Reload();
            Assert.That(orderPage.Actions.Load().SaveAsSettledEnabled, Is.True);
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
            var expectedAdditionalTax = transactionPage.SharesWithheldForTaxesAsDecimal * transactionPage.SharesWithheldFmvOverrideAsDecimal - transactionPage.TaxItems.Single().RateAmountAsDecimal;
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
            Assume.That(Math.Ceiling(tax.RateAmountAsDecimal / fmv), Is.EqualTo(transactionPage.SharesWithheldForTaxesAsDecimal), "Bug 36513: Additional Tax doesn't update when another tax is deleted");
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
            var participantDetailsTax = new ParticipantDetailsTax(Driver, equityHolder.Id, SecuredPage).Reload();
            var withheldTax = participantDetailsTax.TaxWithholdings.Where(x => x.TaxItem == taxItem.Name);
            Assert.That(withheldTax, Has.Exactly(1).Items);
            if (withheldTax.Single().YtdAmountAsDecimal == totalTaxesDue - additionalTax)
                Assert.Inconclusive("Bug 28135: UX - IS4102 Federal Supplemental tax total does not include additional tax");
            Assert.That(withheldTax.Single().YtdAmountAsDecimal, Is.EqualTo(totalTaxesDue));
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
            SecurityTransactionsList.Grid.FilterReset(SecurityTransactionsList.Column.ParticipantId, equityHolderSource.EquityHolderCode);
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

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.SharePrecision = 8;
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Change the DEU precision setting
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(6);
            CompanyActions.SaveAndExit();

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
            NewDividend.EnterPaymentIssueDate(divDate);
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
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            if (payment == DividendEquivalentType.Cash)
                Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted).Within(0.001));
            else
                Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted).Within(0.001));
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            var gridRow = dividendPreviewPage.Grid.GetData().Rows[0];
            Assert.That(gridRow.DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001));
            decimal actualDeShares = 0m;
            if (payment == DividendEquivalentType.Stock)
            {
                actualDeShares = dividendPreviewPage.TotalDivDeSharesOrUnitsAsDecimal;
                Assume.That(actualDeShares, Is.EqualTo(expectedDeShares).Within(0.001),
                    "TODO: Can stock dividends be fractional?");
                if (isDividend)
                {
                    Assert.That(gridRow.DecimalField(NewDividendPreview.Column.SharesPaid), Is.EqualTo(expectedDeShares).Within(0.001), "SharesPaid");
                }
                else
                {
                    Assert.That(gridRow.DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(expectedDeShares).Within(0.001), "DivDeShares");
                }
            }

            // Process the dividend/DEU
            dividendPreviewPage.ProcessAll();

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
            gridRow = dividendPreviewPage.Grid.GetData().Rows[0];
            Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001), "SharesUnitsHeld");
            if (payment == DividendEquivalentType.Stock)
            {
                Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.DivDeShares), Is.EqualTo(expectedDeShares).Within(0.001), "DivDeShares");
                if (!isDividend)
                {
                    Assume.That(gridRow.DecimalField(DividendDEUDetail.Column.VestedDeShares), Is.EqualTo(actualDeShares / 4).Within(0.001),
                        "VestedDeShares / Bug 44519: Issues with multi-tranche fractional DEU distribution");
                    Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.UnvestedDeShares), Is.EqualTo(actualDeShares * 3 / 4).Within(0.001), "UnvestedDeShares");
                }
            }

            if (!isDividend)
            {
                // Open the Transactions tab in the award details
                var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();
                if (payment == DividendEquivalentType.Stock)
                {
                    var taxableEventRow = awardTransactionsPage.TaxableEventsGridRows.First();
                    Assert.That(taxableEventRow.DeSharesTaxed, Is.EqualTo(actualDeShares / 4).Within(0.001), "DE Shares Taxed / Bug 38808: Fractional dividend equivalents get rounded when processing Vest with Release");
                }

                var dividendRow = awardTransactionsPage.DividendEquivalentsGridRows.Single();
                Assert.That(dividendRow.UnvestedAwardSharesOnRecordDate, Is.EqualTo(sharesGranted).Within(0.001), "Unvested Award Shares on Record Date");
                if (payment == DividendEquivalentType.Stock)
                {
                    Assert.That(dividendRow.SharesAwarded, Is.EqualTo(expectedDeShares).Within(0.001), "Shares Awarded");
                }

                // Open the transaction details
                var transactionPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber, TransactionType.FullRSTax);
                Assert.That(transactionPage.DeShares, Is.EqualTo(actualDeShares / 4).Within(0.001), "DeShares / Bug 38808: Fractional dividend equivalents get rounded when processing Vest with Release");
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
            var precision = 6;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.SharePrecision = precision;
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Log out in order to update the share precision in userProfileLocal
            LoginPage.Load();

            // Change the DEU precision setting
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(precision);
            CompanyActions.SaveAndExit();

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
            NewDividend.EnterPaymentIssueDate(divDate);
            NewDividend.TypeDeu.Select();
            NewDividend.SelectDeuPaymentMethod(DividendEquivalentType.Stock);
            NewDividend.EnterAmount(amountPerUnit);
            NewDividend.EnterFmvForExerciseDate(fmv);
            NewDividend.SelectDeuPlan(plan.PlanName);

            // Process the dividend/DEU
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();
            dividendPreviewPage.ProcessAll();

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(terminationDate, TermReason.ForCause);

            // Open the Transactions tab in the award details
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var dividendRow = awardTransactionsPage.DividendEquivalentsGridRows.Single();
            Assert.That(dividendRow.SharesAwarded, Is.EqualTo(expectedDeShares).Within(1e-6));
            Assert.That(dividendRow.DeSharesCancelled, Is.EqualTo(expectedDeShares).Within(1e-6));

            // Open the Cancellations tab in the award details
            var awardCancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(awardCancellationsPage.Items.Single().DeSharesCancelled, Is.EqualTo(expectedDeShares).Within(1e-6));

            // Open DEU Detail
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            var dividendDetailPage = DividendsAndDeusSummary.OpenFirst();
            Assert.That(dividendPreviewPage.Grid.GetColumnOfDecimals(DividendDEUDetail.Column.CancelledDeShares).Single(), Is.EqualTo(expectedDeShares).Within(1e-6));
        }

        [TestCase(DividendEquivalentType.Cash)]
        [TestCase(DividendEquivalentType.Stock)]
        public void FractionalAwardWithNonFractionalDividend(DividendEquivalentType payment)
        {
            var amountPerUnit = 5.1m;
            var fmv = 18;
            var sharesGranted = StaticRandom.GetDecimal(50, 200);
            var expectedCashValue = sharesGranted * amountPerUnit;
            var expectedDeShares = Math.Floor(expectedCashValue / fmv);
            var awardDate = DateTime.Today.AddMonths(-18);
            var divDate = awardDate.AddMonths(1);
            var dividendName = GetNextName();

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.SharePrecision = 3;
            foreach (var deConfiguration in plan.DividendEquivalentConfigurations)
                deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Change the DEU precision setting
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(0);
            CompanyActions.SaveAndExit();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an award
            var award = AwardFactory.CreateRSU(equityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateFourYear25.Id, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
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
            NewDividend.EnterPaymentIssueDate(divDate);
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

            // Open the preview page and check the values measured in shares
            var dividendPreviewPage = new NewDividendActions(Driver).PreviewDividendDeuCreation();

            // TODO: Should underlying shares be rounded according to the plan precision or the DE precision?

            ////Assert.That(dividendPreviewPage.TotalSharesUnitsHeldAsDecimal, Is.EqualTo(sharesGranted).Within(0.001));
            Assert.That(dividendPreviewPage.Grid.Count, Is.EqualTo(1));
            var gridRow = dividendPreviewPage.Grid.GetData().Rows[0];
            ////Assert.That(gridRow.DecimalField(NewDividendPreview.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001));
            decimal actualDeShares = 0m;
            if (payment == DividendEquivalentType.Stock)
            {
                actualDeShares = dividendPreviewPage.TotalDivDeSharesOrUnitsAsDecimal;
                Assert.That(actualDeShares, Is.EqualTo(expectedDeShares).Within(0.001), "TotalDivDeShares");
                Assert.That(gridRow.DecimalField(NewDividendPreview.Column.DivDeShares), Is.EqualTo(expectedDeShares).Within(0.001), "DivDeShares");
            }

            // Process the dividend/DEU
            dividendPreviewPage.ProcessAll();

            // Process Vest with Release
            ProcessRsEventsPage.Load().Process(award.AwardNumber, RsEventTypes.VestWithRelease);

            // Check the values on the dividend summary page
            DividendsAndDeusSummary.Load();
            DividendsAndDeusSummary.Grid.FilterBy(DividendsAndDeusSummary.Column.DivDeIdentifier, dividendName);
            Assert.That(DividendsAndDeusSummary.Grid.Count, Is.EqualTo(1));
            ////Assert.That(DividendsAndDeusSummary.Grid.GetData().Rows[0].DecimalField(DividendsAndDeusSummary.Column.UnderlyingSharesHeld), Is.EqualTo(sharesGranted).Within(0.001));
            if (payment == DividendEquivalentType.Stock)
                Assert.That(DividendsAndDeusSummary.Grid.GetData().Rows[0].DecimalField(DividendsAndDeusSummary.Column.TotalSharesPaid), Is.EqualTo(expectedDeShares).Within(0.001));

            // Check the values in the dividend details
            var dividendDetailPage = DividendsAndDeusSummary.OpenFirst();
            gridRow = dividendPreviewPage.Grid.GetData().Rows[0];
            ////Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.SharesUnitsHeld), Is.EqualTo(sharesGranted).Within(0.001), "SharesUnitsHeld");
            if (payment == DividendEquivalentType.Stock)
            {
                Assert.That(gridRow.DecimalField(DividendDEUDetail.Column.DivDeShares), Is.EqualTo(expectedDeShares), "DivDeShares");
            }
            // Open the Transactions tab in the award details
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, AwardType.RSU, award.Id, SecuredPage).Load();
            if (payment == DividendEquivalentType.Stock)
            {
                Assume.That(awardTransactionsPage.TaxableEventsGrid.GetColumnOfDecimals(GrantDetailsTransactions.TaxableEventsGridColumn.DeSharesTaxed).Sum(), Is.EqualTo(actualDeShares),
                    "DE Shares Taxed / Bug 44519: Issues with multi-tranche fractional DEU distribution");
            }

            var dividendRow = awardTransactionsPage.DividendEquivalentsGridRows.Single();
            ////Assert.That(dividendRow.DecimalField("Unvested Award Shares on Record Date"), Is.EqualTo(sharesGranted).Within(0.001), "Unvested Award Shares on Record Date");
            if (payment == DividendEquivalentType.Stock)
            {
                Assert.That(dividendRow.SharesAwarded, Is.EqualTo(expectedDeShares).Within(0.001), "Shares Awarded");
            }

            // Open the DE schedule
            var deVestingScheduleModal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            if (payment == DividendEquivalentType.Stock)
            {
                Assume.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal),
                    Is.All.Matches<decimal>(x => x == Math.Floor(x)),
                    "DE share values should be integers / Bug 44519: Issues with multi-tranche fractional DEU distribution");
            }
            else
            {
                Assume.That(deVestingScheduleModal.Segments.Select(s => s.SharesAsDecimal),
                    Is.All.Zero, "DE share values should all be zero / Bug 44519: Issues with multi-tranche fractional DEU distribution");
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


        [TestCase(AwardType.NQSO, AwardPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.SellToCover)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.SellToCover)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.FromSaleProceeds)]
        [TestCase(AwardType.PNQ, AwardPaymentMethod.WithholdToCover)]
        public void ExercisePaymentMethodsFractionalShares(AwardType awardType, AwardPaymentMethod awardPaymentMethod)
        {
            var sharesGranted = StaticRandom.GetDecimal(50, 100);
            var fmv = 33;
            var taxPaymentMethod =
                awardPaymentMethod == AwardPaymentMethod.SellToCover ? TaxPaymentMethod.SellToCover :
                awardPaymentMethod == AwardPaymentMethod.WithholdToCover ? TaxPaymentMethod.WithholdToCover :
                awardPaymentMethod == AwardPaymentMethod.FromSaleProceeds ? TaxPaymentMethod.FromSaleProceeds :
                TaxPaymentMethod.CashCheck;

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.Id);
            plan.SharePrecision = 8;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Need to re-login for userProfileLocal to update
            LoginPage.Load();

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant with a fractional number of shares, all vested 
            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, plan.Id,
                FixtureEntityBin.VestingTemplateOneMonth.Id, FixtureEntityBin.PerformanceCycleOneMonth.Id,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = 5;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Process vesting for PNQ
            if (awardType == AwardType.PNQ)
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(grant.AwardNumber, 100);
                ProcessPerformanceEvents.Load().PerformanceNqVesting(grant.AwardNumber);
            }

            // Exercise all shares
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Modeled);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            if (awardPaymentMethod != AwardPaymentMethod.FromSaleProceeds)
                NewOptionExercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesGranted);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            if (awardPaymentMethod == AwardPaymentMethod.SellToCover || awardPaymentMethod == AwardPaymentMethod.FromSaleProceeds)
                NewOptionExercisePage.EnterSalePrice(fmv);
            else if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
                NewOptionExercisePage.EnterFmvForSharePayment(fmv);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            var transactionPage = NewOptionExercisePage.SaveExercise();

            // Check fields in the exercise details
            var expectedSharesPaid = transactionPage.TotalGrantPriceAsDecimal / fmv;

            if (awardPaymentMethod == AwardPaymentMethod.SellToCover)
            {
                var sharesSold = transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Sold").ShareValueAsDecimal;
                Assert.That(sharesSold, Is.EqualTo(Math.Ceiling(expectedSharesPaid)), "Shares Sold");
            }
            else if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
            {
                var sharesWithheld = transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Withheld/Swapped").ShareValueAsDecimal;
                Assert.That(sharesWithheld, Is.EqualTo(Math.Floor(expectedSharesPaid)).Within(1e-8), "Shares Withheld/Swapped");
            }
            else if (awardPaymentMethod == AwardPaymentMethod.FromSaleProceeds)
            {
                var sharesSold = transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Sold").ShareValueAsDecimal;
                Assert.That(sharesSold, Is.EqualTo(sharesGranted).Within(1e-8), "Shares Sold");
            }
        }

        [Test]
        [Priority(2)]
        public void ChangingPortalSettingsShouldUpdateLastModDateTime_TC42786()
        {
            CompanyConfigurePortal.Load();
            var newEnableExerciseVisibility = !CompanyConfigurePortal.EnableExerciseVisibility;
            CompanyConfigurePortal.EnableExerciseVisibility = newEnableExerciseVisibility;
            CompanyConfigurePortal.Actions.Save();

            var companyEntity = Db.Database.BS__EMS_COMPANIES.Single(x => x.COMPANYID == CompanyId);
            var companyExtendedEntity = Db.Database.EMS_COMPANY_EXTENDED.Single(x => x.COMPANYID == CompanyId);

            Db.Database.Entry(companyEntity).Reload();
            Db.Database.Entry(companyExtendedEntity).Reload();

            Assert.That(companyEntity.LASTMODDATETIME, Is.EqualTo(Db.SysDate()).Within(TimeSpan.FromMinutes(1)));
            Assert.That(companyEntity.LASTMODUSERID, Is.EqualTo(UserId));
            Assert.That(companyExtendedEntity.PPT_ENBL_EXER, Is.EqualTo(newEnableExerciseVisibility ? "Y" : "N"));
        }

        [Test]
        public void DontAllowToSaveDividendEquivalentVestingSegmentsWithExcessivePrecision_TC45081()
        {
            var awardType = AwardType.RSU;

            // Set the DEU precision to 3
            CompanyGeneral.Load();
            CompanyGeneral.EnterDeuPrecision(3);
            CompanyActions.SaveAndExit();

            // Create a plan with DEUs enabled
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, FixtureEntityBin.Security.Id);
            var deConfiguration = plan.DividendEquivalentConfigurations.Single(c => c.AwardType == awardType);
            deConfiguration.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateRSU(FixtureEntityBin.EquityHolder.Id, plan.Id, FixtureEntityBin.VestingTemplateFourYear25.Id, DateTime.Today.AddMonths(-6));
            award.AwardNumber = GetNextName();
            award.SharesGranted = 2000;
            award.DividendEquivalentType = DividendEquivalentType.EitherCashOrStock;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Create a DEU
            var deu = DividendFactory.CreateDeu(award, GetNextName(), DividendEquivalentType.Stock);
            deu.Transactions = ApiClient.GetDividendEquivalentPreview(deu);
            TestTemporaryEntities.CreateDividendEquivalent(deu);

            // Open transactions tab in the award detail
            var awardTransactionsPage = new GrantDetailsTransactions(Driver, awardType, award.Id, SecuredPage).Load();

            // Click on a row in the dividend equivalent grid and wait for the dialog to appear
            var modal = awardTransactionsPage.OpenDividendEquivalentVestingSchedule(0);
            var deuShares = modal.Segments.Select(s => s.SharesAsDecimal).ToList();

            // Enter a number of shares with 4 digits after the decimal point and try to save
            modal.Segments[1].EnterShares(1.1234m);
            modal.Segments[2].EnterShares(modal.ShareTotal - modal.Segments[0].SharesAsDecimal - modal.Segments[1].SharesAsDecimal - modal.Segments[3].SharesAsDecimal);
            var alert = modal.SaveExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo("The shares field with seg#2 has the wrong precision. The maximum precision allowed here is 3."));
            alert.Close();

            // Enter a number of shares with 3 digits after the decimal point and save
            modal.Segments[1].EnterShares(1.123m);
            modal.Segments[2].EnterShares(modal.ShareTotal - modal.Segments[0].SharesAsDecimal - modal.Segments[1].SharesAsDecimal - modal.Segments[3].SharesAsDecimal);
            modal.Save();
        }
    }
}
