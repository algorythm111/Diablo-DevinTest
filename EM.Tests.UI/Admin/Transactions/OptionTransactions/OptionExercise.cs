using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Equityholders.Enums;

namespace EM.Tests.UI.Admin.Transactions.OptionTransactions
{
    public class OptionExercise : BaseDiabloTest
    {
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        public void RevertSettledToTransacted_TC22538(AwardType awardType)
        {
            var grant = AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(1);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
            {
                if (awardType == AwardType.SSAR)
                    NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
                else
                    NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            }
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.SaveExercise();

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Settled));

            transactionDetailsPage.Actions.SaveAsTransacted();
            transactionDetailsPage.Reload();
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Transacted));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void EditOptionExercise_TC20739(AwardType awardType)
        {
            const int sharesGranted = 100;
            const int oldSharesExercised = 100;
            const int newSharesExercised = 50;
            const decimal oldSalePrice = 88.88m;
            const decimal newSalePrice = 99.99m;

            var grant = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            grant.SharesGranted = sharesGranted;
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.SharesToExercise = oldSharesExercised;
            exerciseSubmission.SalePrice = oldSalePrice;
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            Assert.That(transactionDetailsPage.SharesExercisedAsDecimal, Is.EqualTo(oldSharesExercised));
            Assert.That(transactionDetailsPage.SalePriceAsDecimal, Is.EqualTo(oldSalePrice));

            transactionDetailsPage.EnterSharesExercised(newSharesExercised);
            transactionDetailsPage.EnterSalePrice(newSalePrice);
            transactionDetailsPage.Actions.RecalculateAndSave();

            transactionDetailsPage.Reload();
            Assert.That(transactionDetailsPage.SharesExercisedAsDecimal, Is.EqualTo(newSharesExercised));
            Assert.That(transactionDetailsPage.SalePriceAsDecimal, Is.EqualTo(newSalePrice));
        }

        [Test]
        [Priority(2)]
        public void CashValueFormatting_TC24325()
        {
            const int sharesGranted = 91;
            const decimal grantPrice = 110;
            const decimal salePrice = 88.88m;
            const decimal fmv = 150m;

            var grant = AwardFactory.CreateNQSO(
                equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth,
                DateTime.Today.AddMonths(-2));
            grant.SharesGranted = sharesGranted;
            grant.GrantPrice = grantPrice;
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.SharesToExercise = sharesGranted;
            exerciseSubmission.SalePrice = salePrice;
            exerciseSubmission.FMVforExerciseDate = fmv;
            exerciseSubmission.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);

            string ordinaryIncome = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Ordinary Income").CashValue;
            string totalGrantPrice = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Grant Price").CashValue;
            string totalTaxesDue = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due").CashValue;
            string totalExerciseCost = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Exercise Cost").CashValue;
            string totalTransactionCost = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Transaction Cost").CashValue;
            string netToParticipant = transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Net to Participant").CashValue;

            string cashPattern = @"^\$\d+(,\d\d\d)*\.\d\d$";
            Assert.That(ordinaryIncome, Does.Match(cashPattern));
            Assert.That(totalGrantPrice, Does.Match(cashPattern));
            Assert.That(totalTaxesDue, Does.Match(cashPattern));
            Assert.That(totalExerciseCost, Does.Match(cashPattern));
            Assert.That(totalTransactionCost, Does.Match(cashPattern));
            Assert.That(netToParticipant, Does.Match(cashPattern));
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        public void CanSelectTaxPaymentMethod_TC22937(AwardType awardType)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllExercisePaymentMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var taxPaymentMethods = plan.ExercisePaymentShareElections
                .Where(e => e.AwardType == awardType)
                .SelectMany(e => e.AllowedTaxPaymentMethods)
                .Select(m => m.GetDescription())
                .Concat(new[] { "" })
                .ToList();

            if (awardType == AwardType.ISO)
                taxPaymentMethods.Add("None");

            var grant = AwardFactory.CreateAward(
                awardType, equityHolder.Id, plan.Id,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);

            Assert.That(NewOptionExercisePage.TaxPricePaymentMethodOptions, Is.EquivalentTo(taxPaymentMethods));
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        public void CanSelectGrantPaymentMethod_TC22938(AwardType awardType)
        {
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllExercisePaymentMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var grantPaymentMethods = plan.ExercisePaymentShareElections
                .Where(e => e.AwardType == awardType)
                .SelectMany(e => e.AllowedGrantPaymentMethods)
                .Select(m => m.GetDescription())
                .Concat(new[] { "", "Cashless" })
                .ToList();

            if (awardType == AwardType.SSAR)
                grantPaymentMethods.Add("Other");

            var grantPaymentFieldShouldBeDisplayed = awardType != AwardType.CSAR;

            var grant = AwardFactory.CreateAward(
                awardType, equityHolder.Id, plan.Id,
                TestData.VestingTemplateId.OneMonth, TestData.PerformanceCycleId.OneMonthCycle,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            Assert.That(NewOptionExercisePage.GrantPricePaymentMethodDisplayed, Is.EqualTo(grantPaymentFieldShouldBeDisplayed));
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
                Assert.That(NewOptionExercisePage.GrantPricePaymentMethodOptions, Is.EquivalentTo(grantPaymentMethods));
        }

        [Test]
        [Priority(1)]
        public void TerminationDateInExerciseDetails_TC32411()
        {
            var awardType = AwardType.NQSO;
            var awardDate = DateTime.Today.AddMonths(-14);
            var terminationExercisePeriodDays = 90;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SetTerminationConfiguration(awardType, TerminationType.Involuntary, TerminationAction.Forfeit, TerminationExercisePeriod.Days, terminationExercisePeriodDays);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var vestingTemplate = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.OneYear);
            var grant = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplate.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Load().Terminate(DateTime.Today, TermReason.Involuntary);

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.SaveExercise(DateTime.Today, grant.SharesVested.Value, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            Assert.That(transactionDetailsPage.ParticipantStatus, Is.EqualTo("Terminated"));
            Assert.That(transactionDetailsPage.TerminationDateAsDateTime, Is.EqualTo(DateTime.Today));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [Priority(2)]
        public void ParticipantStatusInExerciseDetails_TC44337(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            Assert.That(transactionDetailsPage.ParticipantStatusAsEnum, Is.EqualTo(EquityHolderStatus.Active));

            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Load().Terminate(DateTime.Today, TermReason.Involuntary);

            EquityTransactionsList.Load();
            transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            Assert.That(transactionDetailsPage.ParticipantStatusAsEnum, Is.EqualTo(EquityHolderStatus.Terminated));
        }

        [Test]
        [Priority(1)]
        public void ChangingSalePriceInSellToCoverExercise_TC30408()
        {
            var awardType = AwardType.NQSO;

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllExercisePaymentMethods();
            plan.UseSalePriceToCalcTaxableCompForSellAll = true;
            plan.UseSalePriceToCalcTaxableCompForSellToCover = true;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var grant = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, null, DateTime.Today.AddDays(-7));
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(grant.ShareBalance);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.SellToCover);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.SellToCover);
            NewOptionExercisePage.EnterSalePrice(100);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SaveExercise();

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            var ordinaryIncome1 = transactionDetailsPage.OrdinaryIncomeAsDecimal;

            transactionDetailsPage.EnterFmvOnExerciseDate(transactionDetailsPage.FmvOnExerciseDateAsDecimal * 2);
            transactionDetailsPage.Actions.RecalculateAndSave();
            Assert.That(transactionDetailsPage.OrdinaryIncomeAsDecimal, Is.EqualTo(ordinaryIncome1));

            transactionDetailsPage.EnterSalePrice(150);
            transactionDetailsPage.Actions.RecalculateAndSave();
            var ordinaryIncome2 = transactionDetailsPage.OrdinaryIncomeAsDecimal;
            Assert.That(ordinaryIncome2, Is.GreaterThan(ordinaryIncome1));

            transactionDetailsPage.Actions.SaveAsSettled();
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Settled));
            Assert.That(transactionDetailsPage.SalePriceEnabled, Is.False);

            transactionDetailsPage.Actions.SaveAsTransacted();
            Assert.That(transactionDetailsPage.ExerciseStatusAsEnum, Is.EqualTo(ExerciseStatus.Transacted));
            Assert.That(transactionDetailsPage.SalePriceEnabled, Is.True);
            transactionDetailsPage.EnterSalePrice(200);
            transactionDetailsPage.Actions.RecalculateAndSave();
            var ordinaryIncome3 = transactionDetailsPage.OrdinaryIncomeAsDecimal;
            Assert.That(ordinaryIncome3, Is.GreaterThan(ordinaryIncome2));
        }

        [Test]
        [Priority(1)]
        public void SettlementDateInExerciseDetails_TC31112()
        {
            var settlementDate = DateTime.Today;
            var newSettlementDate = DateTime.Today.AddDays(-1);

            var grant = AwardFactory.CreateNQSO(
                equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = FixtureTemporaryEntities.CreateExercise(exerciseSubmission);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(grant.AwardNumber);
            transactionDetailsPage.EnterSettlementDate(settlementDate);
            var orderDetailsPage = TransactionDetailsTabBar.OrderDetails();
            Assert.That(orderDetailsPage.SettlementDateAsDateTime, Is.EqualTo(settlementDate));
            transactionDetailsPage.EnterSettlementDate(newSettlementDate);
            transactionDetailsPage = TransactionDetailsTabBar.ExerciseDetails();
            Assert.That(transactionDetailsPage.SettlementDateAsDateTime, Is.EqualTo(newSettlementDate));

            transactionDetailsPage.Actions.RecalculateAndSave();
            transactionDetailsPage = transactionDetailsPage.Actions.SaveAsSettled();
            Assert.True(transactionDetailsPage.SettlementDateReadOnly);
            orderDetailsPage = TransactionDetailsTabBar.OrderDetails();
            Assert.True(orderDetailsPage.SettlementDateReadOnly);
        }

        //[TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        //[TestCase(AwardType.CSAR)]
        //[TestCase(AwardType.SSAR)]
        [Priority(2)]
        public void DontAllow83bElectionIfNotEarlyExercised_TC22529(AwardType awardType)
        {
            var grant = AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(1);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Settled);
            if (awardType == AwardType.SSAR)
                NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
            else if (awardType != AwardType.CSAR)
                NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.Select83bElection();
            NewOptionExercisePage.EnterElectionDate(DiabloHelper.Today());
            var alert = NewOptionExercisePage.SaveExerciseExpectingError();

            Assert.That(alert.MessageText, Does.Contain("must allow early exercises"));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [Priority(3)]
        public void SharesIssuedAfterStockSwap_TC15847(AwardType awardType)
        {
            const int sharesToExercise = 50;
            const int taxRate = 20;
            const decimal fmvFactor = 2;
            decimal expectedTaxesDue = awardType == AwardType.ISO ? 0 : sharesToExercise * taxRate / (100 * fmvFactor);
            decimal expectedGrantPrice = sharesToExercise / fmvFactor;

            var award = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            decimal fmv = award.GrantPrice * fmvFactor;

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.StockSwap);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.StockSwap);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            NewOptionExercisePage.EnterFmvForSharePayment(fmv);
            NewOptionExercisePage.AttestationBox.Select();
            var transactionDetailsPage = NewOptionExercisePage.SaveExercise();

            transactionDetailsPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, taxRate);
            transactionDetailsPage = transactionDetailsPage.Actions.SaveAsSettled();

            decimal sharesExercised = transactionDetailsPage.SharesExercisedAsDecimal;
            int grantPrice = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Grant Price").ShareValueAsDecimal;
            int taxesDue = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due").ShareValueAsDecimal;
            int sharesSwapped = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Withheld/Swapped").ShareValueAsDecimal;
            decimal sharesIssued = transactionDetailsPage.SecurityIssuanceRecords.Single().IssuedShares;
            Assert.Multiple(() =>
            {
                Assert.That(sharesExercised, Is.EqualTo(sharesToExercise));
                Assert.That(grantPrice, Is.EqualTo(expectedGrantPrice));
                Assert.That(taxesDue, Is.EqualTo(expectedTaxesDue));
                Assert.That(sharesSwapped, Is.EqualTo(grantPrice + taxesDue));
                Assert.That(sharesIssued, Is.EqualTo(sharesExercised - sharesSwapped));
            });
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [Priority(3)]
        public void StockSwapSurrendered_TC15848(AwardType awardType)
        {
            const int sharesToExercise = 50;
            const int surrenderedShares = 79;

            var award = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            decimal fmv = award.GrantPrice * 2;

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.StockSwap);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.StockSwap);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            NewOptionExercisePage.EnterFmvForSharePayment(fmv);
            NewOptionExercisePage.SetSurrenderShares(surrenderedShares);
            var transactionDetailsPage = NewOptionExercisePage.SaveExercise();

            Assert.That(transactionDetailsPage.StockSwapPaymentMethod, Is.EqualTo("Surrender"));
            Assert.That(transactionDetailsPage.SurrenderedShares, Is.EqualTo(surrenderedShares));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [Priority(3)]
        public void OrdinaryIncomeCalculation_TC15851(AwardType awardType)
        {
            const int sharesToExercise = 50;
            decimal fmvFactor = (decimal)StaticRandom.GetDouble(1.5, 3);

            var award = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            decimal fmv = Math.Round(award.GrantPrice * fmvFactor);
            decimal expectedOrdinaryIncome;
            if (awardType == AwardType.ISO)
                expectedOrdinaryIncome = 0;
            else if (awardType == AwardType.SSAR)
            {
                int sarShares = (int)decimal.Floor((fmv - award.GrantPrice) * sharesToExercise / fmv);
                expectedOrdinaryIncome = sarShares * fmv;
            }
            else
                expectedOrdinaryIncome = (fmv - award.GrantPrice) * sharesToExercise;

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            if (awardType == AwardType.SSAR)
                NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
            else if (awardType != AwardType.CSAR)
                NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            var transactionDetailsPage = NewOptionExercisePage.SaveExercise();

            int ordinaryIncome = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Ordinary Income").CashValueAsDecimal;
            Assert.That(ordinaryIncome, Is.EqualTo(expectedOrdinaryIncome));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [Priority(1)]
        public void PrintingExerciseSummary_TC31845(AwardType awardType)
        {
            // Create an award with vested shares
            var award = (IStockOption)AwardFactory.CreateAward(
                awardType, equityHolder.Id, TestData.PlanId.OptionPlan,
                TestData.VestingTemplateId.OneMonth, null,
                DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process an exercise
            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            // Open the exercise detail page
            var transactionPage = new TransactionDetails(Driver, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail, SecuredPage).Reload();
            Assert.That(transactionPage.GrantNumber, Is.EqualTo(award.AwardNumber));

            // Open the summary dialog
            using (var summaryModal = transactionPage.Actions.PrintSummary())
            {
                Assert.That(summaryModal.PrintButtonEnabled);
            }
        }

        [Test]
        [Priority(1)]
        public void ISOTaxedAsNQSOAfterTermination_TC32412()
        {
            var awardDate = DateTime.Today.AddMonths(-14);
            var grantPrice = 5;
            var exercisePrice = 50;

            // Create a security with the price on the exercise date higher than on the grant date
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(awardDate.AddDays(15), 30, grantPrice);
            security.AddMarketPrices(DateTime.Today.AddDays(15), 30, exercisePrice);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan with exercise period of 90 days
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.SetTerminationConfiguration(AwardType.ISO, TerminationType.Voluntary, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 90);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant with vested shares
            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = grantPrice;
            award.SharesGranted = 1000;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant
            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Reload().Terminate(DateTime.Today, TermReason.Voluntary);

            // Exercise 500 shares and check that there is no ordinary income
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            var transactionPage = NewOptionExercisePage.SaveExercise(DateTime.Today, 500, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(0));

            // Select "Taxed as NQ" in the grant profile
            var grantProfile = new GrantDetailsProfile(Driver, AwardType.ISO, award.Id, SecuredPage).Load();
            grantProfile.IsoTaxAsNqso.Select();
            grantProfile.Actions.Save();

            // Exercise another 500 shares and check that this time there is non-zero ordinary income
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            transactionPage = NewOptionExercisePage.SaveExercise(DateTime.Today, 500, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.GreaterThan(0));
        }

        [Test]
        public void ISONotTaxedAsNQSOAfterTerminationAndRehire()
        {
            var awardDate = DateTime.Today.AddMonths(-26);
            var terminationDate = DateTime.Today.AddMonths(-6);
            var rehireDate = DateTime.Today.AddMonths(-5);

            // Create a plan with exercise period of 24 months
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SetTerminationConfiguration(AwardType.ISO, TerminationType.Voluntary, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 24);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant vested 14 months ago
            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award.GrantPrice = 5;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Terminate the participant 6 months ago
            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Reload().Terminate(terminationDate, TermReason.Voluntary);

            // Rehire them 5 months ago
            participantProfile.Reload().Activate(rehireDate);

            // Exercise the option and check that there is no ordinary income
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            var transactionPage = NewOptionExercisePage.SaveExercise(DateTime.Today, award.SharesGranted, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void ISOTaxedAfter90Days_TC15808()
        {
            var awardDate = DateTime.Today.AddMonths(-26);
            var terminationDate = DateTime.Today.AddMonths(-6);

            // Create a plan with exercise period of 12 months
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.SetTerminationConfiguration(AwardType.ISO, TerminationType.Voluntary, TerminationAction.ContinueVest, TerminationExercisePeriod.Months, 12);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a participant located in California (to ensure there will be taxes)
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = "United States";
            equityHolder.ResidentialAddress.State = "California";
            equityHolder.ResidentialAddress.AsOfDate = new DateTime(2001, 1, 1);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create an ISO grant vested 14 months ago
            var award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneYear, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.GrantPrice = 5;
            ApiClient.UpdateAward(award);

            // Terminate the participant 6 months ago
            var participantProfile = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantProfile.Reload().Terminate(terminationDate, TermReason.Voluntary);

            // Exercise the option and check that there is ordinary income
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            var transactionPage = NewOptionExercisePage.SaveExercise(DateTime.Today, award.SharesGranted, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.GreaterThan(0));
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [Priority(1)]
        public void TaxableCompensationForOptionExercise_TC28543(AwardType awardType)
        {
            var exerciseDate = new DateTime(2017, 10, 25);
            var closePriceOnExerciseDate = 149;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices.Clear();
            security.MarketPrices.Add(new MarketPrice
            {
                PriceDate = exerciseDate.AddDays(-1),
                LowPrice = 138.47m,
                HighPrice = 140,
                ClosePrice = 139,
                SpecialPrice = 149
            });
            security.MarketPrices.Add(new MarketPrice
            {
                PriceDate = exerciseDate,
                LowPrice = 147.25m,
                HighPrice = 150,
                ClosePrice = closePriceOnExerciseDate,
                SpecialPrice = 159
            });
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Select the FMV definitions in the plan profile
            var planFmvPage = new PlanDetailsFmv(Driver, plan.Id, SecuredPage).Load();
            foreach (var fmvDefinitionItem in planFmvPage.Items)
            {
                fmvDefinitionItem.SelectBasis(FMVBasis.Special);
                fmvDefinitionItem.SelectPriceDay(PriceDay.PriorDay);
            }
            var compensationFmvDefinitionItem = planFmvPage.Items.Single(x => x.FairMarketValueCategory == FairMarketValueCategory.Options && x.Label == "Taxable Compensation");
            compensationFmvDefinitionItem.SelectBasis(FMVBasis.Close);
            compensationFmvDefinitionItem.SelectPriceDay(PriceDay.TransactionDay);
            compensationFmvDefinitionItem.SelectExchangeClosedRule(ExchangeClosedRule.FirstBusinessDayPrior);
            planFmvPage.Actions.Save();

            // Create a grant
            var grant = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, exerciseDate.AddMonths(-2));
            grant.SharesGranted = 100;
            grant.GrantPrice = 10;
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // ISO must be set up to be taxed as NQSO in order for there be ordinary income
            if (awardType == AwardType.ISO)
            {
                ((ISO)grant).TaxAsNQSO = true;
                ApiClient.UpdateAward(grant);
            }

            // Process performance events for PNQ
            if (awardType == AwardType.PNQ)
            {
                ApiClient.ProcessPerformanceEvent(grant.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);
                ApiClient.ProcessPerformanceEvent(grant.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 100);
            }

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(exerciseDate);
            NewOptionExercisePage.EnterSharesToExercise(100);
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
            {
                if (awardType == AwardType.SSAR)
                    NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
                else
                    NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            }
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);

            // Check the FMV loaded for the date
            if (awardType == AwardType.CSAR || awardType == AwardType.SSAR)
            {
                Assume.That(NewOptionExercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(closePriceOnExerciseDate),
                    "Bug 26954:UX - FMV for SAR exercises doesn't takes Plan settings into calculation");
            }
            Assert.That(NewOptionExercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(closePriceOnExerciseDate));

            // Open the exercise transaction page and verify ordinary income
            var transactionPage = NewOptionExercisePage.SaveExercise();
            var expectedOrdinaryIncome = (closePriceOnExerciseDate - grant.GrantPrice) * grant.SharesGranted;
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
        }

        [TestCase(AwardType.NQSO)]
        [Priority(1)]
        public void FmvForOptionExercise_TC27418(AwardType awardType)
        {
            var exerciseDate = new DateTime(2017, 8, 31);
            var closePriceOnExerciseDate = 40;

            // Create a security
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices.Clear();
            security.AddMarketPrice(exerciseDate.AddDays(-2), 38);
            security.AddMarketPrice(exerciseDate.AddDays(-1), 39);
            security.AddMarketPrice(exerciseDate, closePriceOnExerciseDate);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Select the FMV definitions in the plan profile
            var planFmvPage = new PlanDetailsFmv(Driver, plan.Id, SecuredPage).Load();
            foreach (var fmvDefinitionItem in planFmvPage.Items)
            {
                fmvDefinitionItem.SelectBasis(FMVBasis.Close);
                fmvDefinitionItem.SelectPriceDay(PriceDay.PriorDay);
            }
            var compensationFmvDefinitionItem = planFmvPage.Items.Single(x => x.FairMarketValueCategory == FairMarketValueCategory.Options && x.Label == "Taxable Compensation");
            compensationFmvDefinitionItem.SelectBasis(FMVBasis.Close);
            compensationFmvDefinitionItem.SelectPriceDay(PriceDay.TransactionDay);
            planFmvPage.Actions.Save();

            // Create a grant
            var grant = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, exerciseDate.AddMonths(-2));
            grant.SharesGranted = 100;
            grant.GrantPrice = 10;
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Process an exercise
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(exerciseDate);
            NewOptionExercisePage.EnterSharesToExercise(100);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);

            // Check the FMV loaded for the date
            Assert.That(NewOptionExercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(closePriceOnExerciseDate));

            // Open the exercise transaction page and verify the ordinary income
            var transactionPage = NewOptionExercisePage.SaveExercise();
            var expectedOrdinaryIncome = (closePriceOnExerciseDate - grant.GrantPrice) * grant.SharesGranted;
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
        }

        [TestCase(AwardType.NQSO, RoundingRule.Down)]
        [TestCase(AwardType.NQSO, RoundingRule.Up)]
        [TestCase(AwardType.SSAR, RoundingRule.Down)]
        [TestCase(AwardType.SSAR, RoundingRule.Up)]
        [Priority(3)]
        public void ChangingTaxRoundingForOptionExercise_TC15849(AwardType awardType, RoundingRule taxRounding)
        {
            var taxAmount = 200;
            var fmv = 87m;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddMonths(-2));
            grant.SharesGranted = 100;
            grant.GrantPrice = 10;
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(grant.SharesGranted);
            if (NewOptionExercisePage.GrantPricePaymentMethodOptions.Contains("Other"))
                NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
            else
                NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.WithholdToCover);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);

            var transactionPage = NewOptionExercisePage.SaveExercise();
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Amount, taxAmount);
            transactionPage.EnterWithholdToCoverFMV(fmv);
            transactionPage.SelectTaxShareRounding(taxRounding);
            transactionPage.Actions.RecalculateAndSave();

            var expectedSharesWithheld = taxRounding == RoundingRule.Up ? Math.Ceiling(taxAmount / fmv) : Math.Floor(taxAmount / fmv);
            int taxesDue = (int)transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due").CashValueAsDecimal;
            int sharesWithheld = (int)transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Withheld/Swapped").ShareValueAsDecimal;
            Assert.That(taxesDue, Is.EqualTo(taxAmount), "Total Taxes Due");
            Assert.That(sharesWithheld, Is.EqualTo(expectedSharesWithheld), "Shares Withheld/Swapped");
        }

        [TestCase(AwardType.NQSO, RoundingRule.Down, AwardPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.NQSO, RoundingRule.Up, AwardPaymentMethod.WithholdToCover)]
        [TestCase(AwardType.NQSO, RoundingRule.Down, AwardPaymentMethod.SellToCover)]
        [TestCase(AwardType.NQSO, RoundingRule.Up, AwardPaymentMethod.SellToCover)]
        [Priority(3)]
        public void ChangingGrantPriceRoundingForOptionExercise_TC15850(AwardType awardType, RoundingRule grantRounding, AwardPaymentMethod awardPaymentMethod)
        {
            var fmv = 87m;
            var sharesGranted = 100;
            var grantPrice = 10;
            var expectedTotalGrantPrice = grantPrice * sharesGranted;

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddMonths(-2));
            grant.SharesGranted = sharesGranted;
            grant.GrantPrice = grantPrice;
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(grant.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesGranted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterFmvForExerciseDate(fmv);
            if (awardPaymentMethod == AwardPaymentMethod.SellToCover)
                NewOptionExercisePage.EnterSalePrice(fmv);
            else
                NewOptionExercisePage.EnterFmvForSharePayment(fmv);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);

            var transactionPage = NewOptionExercisePage.SaveExercise();
            if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
                transactionPage.EnterWithholdToCoverFMV(fmv);
            transactionPage.SelectGrantPriceShareRounding(grantRounding);
            transactionPage.Actions.RecalculateAndSave();

            // Scroll to the Exercise Settlement Details section to make it appear on the screenshot
            // TODO: Remove this.
            Driver.FindElement(By.CssSelector(".card[is-open='ctrl.exerciseSettlementDetails.open']")).ScrollIntoView();
            log.Debug($"Grant Price = {transactionPage.GrantPriceAsDecimal}");
            log.Debug($"Shares Granted = {transactionPage.SharesGrantedAsDecimal}");
            log.Debug($"FMV on Exercise Date = {transactionPage.FmvOnExerciseDateAsDecimal}");
            if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
                log.Debug($"Withhold to Cover FMV = {transactionPage.WithholdToCoverFMVAsDecimal}");
            else
                log.Debug($"Sale Price = {transactionPage.SalePriceAsDecimal}");
            log.Debug($"Share Election = {transactionPage.ShareElection}");

            Assert.That(transactionPage.GrantPriceAsDecimal, Is.EqualTo(grantPrice), "Grant Price");
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted), "Shares Granted");
            Assert.That(transactionPage.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv), "FMV on Exercise Date");
            if (awardPaymentMethod == AwardPaymentMethod.WithholdToCover)
                Assert.That(transactionPage.WithholdToCoverFMVAsDecimal, Is.EqualTo(fmv), "Withhold to Cover FMV");
            else
                Assert.That(transactionPage.SalePriceAsDecimal, Is.EqualTo(fmv), "Sale Price");
            var sharesPaidLabel = awardPaymentMethod == AwardPaymentMethod.WithholdToCover ? "Shares Withheld/Swapped" : "Shares Sold";
            int totalGrantPrice = (int)transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Grant Price").CashValueAsDecimal;
            int sharesPaid = (int)transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == sharesPaidLabel).ShareValueAsDecimal;
            Assert.That(totalGrantPrice, Is.EqualTo(expectedTotalGrantPrice), "Total Grant Price");
            Assert.That(transactionPage.TotalGrantPriceAsDecimal, Is.EqualTo(expectedTotalGrantPrice), "Total Grant Price");

            var feesAndCommissions = transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Fees and Commissions").CashValueAsDecimal;
            var expectedFeeInShares = grantRounding == RoundingRule.Up ? Math.Ceiling(feesAndCommissions / fmv) : Math.Floor(feesAndCommissions / fmv);
            var expectedExerciseCostInShares = grantRounding == RoundingRule.Up ? Math.Ceiling(expectedTotalGrantPrice / fmv) : Math.Floor(expectedTotalGrantPrice / fmv);
            var expectedTransactionCostInShares = expectedFeeInShares + expectedExerciseCostInShares;

            if (grantRounding == RoundingRule.Down && awardPaymentMethod == AwardPaymentMethod.SellToCover)
            {
                Assume.That(sharesPaid, Is.EqualTo(expectedTransactionCostInShares),
                    "Bug 34585:Unable to change grant price share payment rounding method for an STC option exercise");
            }
            Assert.That(sharesPaid, Is.EqualTo(expectedTransactionCostInShares), "Shares paid");
        }

        [TestCase(AwardType.ISO, AwardPaymentMethod.FromAccount, TaxPaymentMethod.Loan)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.PayrollWithholding, TaxPaymentMethod.StockSwap)]
        [TestCase(AwardType.ISO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.CashCheck, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.SellToCover, TaxPaymentMethod.StockSwap)]
        [TestCase(AwardType.NQSO, AwardPaymentMethod.FromSaleProceeds, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.FromSaleProceeds, TaxPaymentMethod.CashCheck)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.Undefined, TaxPaymentMethod.PayrollWithholding)]
        [TestCase(AwardType.SSAR, AwardPaymentMethod.Undefined, TaxPaymentMethod.SellToCover)]
        [TestCase(AwardType.CSAR, AwardPaymentMethod.CashCheck, TaxPaymentMethod.PayrollWithholding)]
        [Priority(2)]
        public void SelectingPaymentMethodForOptionExercise_TC17998(AwardType awardType, AwardPaymentMethod paymentMethod, TaxPaymentMethod taxPaymentMethod)
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process an exercise
            var exercisePage = NewOptionExercisePage.Reload().Process(equityHolder.EquityHolderCode, award.AwardNumber, paymentMethod: paymentMethod, taxPaymentMethod: taxPaymentMethod);

            // Check that the payment methods on the exercise page match the selected ones
            if (paymentMethod == AwardPaymentMethod.FromSaleProceeds)
                Assert.That(exercisePage.TaxPaymentMethodAsEnum, Is.EqualTo(TaxPaymentMethod.FromSaleProceeds));
            else
                Assert.That(exercisePage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
            if (awardType == AwardType.CSAR || awardType == AwardType.SSAR)
                Assert.That(exercisePage.GrantPriceMethod, Is.Empty);
            else
                Assert.That(exercisePage.GrantPriceMethodAsEnum, Is.EqualTo(paymentMethod));
        }

        [TestCase(44873, AwardType.NQSO, ExerciseStatus.Transacted, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(44874, AwardType.ISO, ExerciseStatus.Transacted, AwardPaymentMethod.FromAccount, TaxPaymentMethod.FromAccount)]
        [TestCase(44875, AwardType.NQSO, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(44876, AwardType.ISO, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck)]
        [TestCase(44877, AwardType.NQSO, ExerciseStatus.Transacted, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(44878, AwardType.ISO, ExerciseStatus.Transacted, AwardPaymentMethod.WithholdToCover, TaxPaymentMethod.WithholdToCover)]
        [TestCase(0, AwardType.NQSO, ExerciseStatus.Transacted, AwardPaymentMethod.SellToCover, TaxPaymentMethod.SellToCover)]
        [Priority(2)]
        public void NewOptionExerciseStatusShouldNotDependOnPaymentMethod(int tc, AwardType awardType, ExerciseStatus status, AwardPaymentMethod awardPaymentMethod, TaxPaymentMethod taxPaymentMethod)
        {
            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create an award
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process an exercise
            var exercisePage = NewOptionExercisePage.Reload().Process(equityHolder.EquityHolderCode, award.AwardNumber, paymentMethod: awardPaymentMethod, taxPaymentMethod: taxPaymentMethod, exerciseMode: status);

            // Check the status and payment methods
            Assert.That(exercisePage.ExerciseStatusAsEnum, Is.EqualTo(status));
            Assert.That(exercisePage.TaxPaymentMethodAsEnum, Is.EqualTo(taxPaymentMethod));
            Assert.That(exercisePage.GrantPriceMethodAsEnum, Is.EqualTo(awardPaymentMethod));
        }

        [Test]
        public void ManuallyAddedTaxesInParticipantTaxWithholding()
        {
            var manuallyAddedTaxItem = TestData.TaxItem.Federal;

            var taxItem = TaxItemFactory.CreateTaxItem(TestData.Country.UnitedStates, TestData.State.Colorado, GetNextName()).AddRate(DateTime.Today.AddYears(-10), 7.3m);
            taxItem.Id = TestTemporaryEntities.CreateTaxItem(taxItem);
            var transactions = ApiClient.GetTaxItemTransactions();
            transactions.ForEach(t => t.TaxItems.Add(taxItem));
            ApiClient.SaveTaxItemTransactions(transactions).CheckSuccess();

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.ResidentialAddress.Country = TestData.Country.UnitedStates;
            equityHolder.ResidentialAddress.State = TestData.State.Colorado;
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            award.GrantPrice = 2;
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewOptionExercisePage.Reload();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            var transactionDetailsPage = NewOptionExercisePage.SaveExercise(DateTime.Today, award.SharesGranted, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            Assert.That(transactionDetailsPage.TaxItems.Select(t => t.Item), Does.Contain(taxItem.Name));

            transactionDetailsPage.AddTaxItem(manuallyAddedTaxItem, TaxItemType.Rate, 8);
            transactionDetailsPage.Actions.RecalculateAndSave();

            var participantTaxPage = new ParticipantDetailsTax(Driver, equityHolder.Id, SecuredPage).Load();
            var participantTaxItems = participantTaxPage.TaxWithholdings.Select(tw => tw.TaxItem).ToArray();
            Assert.That(participantTaxItems, Does.Contain(taxItem.Name));
            Assume.That(participantTaxItems, Does.Contain(manuallyAddedTaxItem), "Bug 36067: Manually added taxes don't appear in participant's tax withholdings");
        }

        [Test]
        [Priority(2)]
        public void SavingExerciseBrokerFee_TC37603()
        {
            var brokerFee = 10.55m;

            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            var transactionId = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedId();

            var orderDetailsPage = new ExerciseOrderDetails(Driver, transactionId, SecuredPage).Load();
            orderDetailsPage.EnterBrokerFee(brokerFee);
            orderDetailsPage.Actions.Save();

            orderDetailsPage.Reload();
            Assert.That(orderDetailsPage.BrokerFeeAsDecimal, Is.EqualTo(brokerFee));
        }

        [Test]
        [Priority(2)]
        public void ClientExerciseIdInTransactionList_TC22948()
        {
            var award = AwardFactory.CreateNQSO(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            var transactionId = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedId();

            var exercise = ApiClient.GetExercise(transactionId);
            exercise.ClientExerciseId = GetNextName();
            ApiClient.UpdateExercise(exercise);

            var transactionDetailsPage = EquityTransactionsList.Load().OpenTransaction(award.AwardNumber);
            Assert.That(transactionDetailsPage.ClientExerciseId, Is.EqualTo(exercise.ClientExerciseId));
        }

        [Test]
        [Priority(2)]
        public void SsarExerciseDetails_TC24322()
        {
            var sharesGranted = StaticRandom.GetInt(50, 200);
            var sharesToExercise = StaticRandom.GetInt(40, sharesGranted);
            var fmv = StaticRandom.GetInt(150, 250);
            var taxRate = 7;
            var grantPrice = 5;

            var expectedAppreciationValue = sharesToExercise * (fmv - grantPrice);
            var expectedAppreciationShares = (int)Math.Floor((decimal)expectedAppreciationValue / fmv);
            var expectedOrdinaryIncome = expectedAppreciationShares * fmv;
            var expectedTaxesDue = expectedOrdinaryIncome * taxRate / 100m;

            // Create a participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var grant = AwardFactory.CreateSSAR(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            grant.AwardNumber = GetNextName();
            grant.SetSharesGranted(sharesGranted);
            grant.GrantPrice = grantPrice;
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            // Exercise shares
            NewOptionExercisePage.Load();
            var transactionPage = NewOptionExercisePage.Process(equityHolder.EquityHolderCode, grant.AwardNumber, DateTime.Today, sharesToExercise, ExerciseStatus.Transacted, AwardPaymentMethod.Undefined, TaxPaymentMethod.WithholdToCover, fmv);

            // Add a tax
            transactionPage.AddTaxItem(TestData.TaxItem.Federal, TaxItemType.Rate, taxRate);
            transactionPage.Actions.SaveAsSettled();

            // Check fields in the exercise details
            var expectedSharesWithheld = Math.Floor(expectedTaxesDue / transactionPage.WitholdToCoverFmvAsDecimal);
            var expectedResidual = expectedSharesWithheld * transactionPage.WitholdToCoverFmvAsDecimal - expectedTaxesDue;
            Assert.That(transactionPage.SharesGrantedAsDecimal, Is.EqualTo(sharesGranted));
            Assert.That(transactionPage.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
            Assert.That(transactionPage.SarAppreciationFMVAsDecimal, Is.EqualTo(fmv));
            Assert.That(transactionPage.SarAppreciationSharesAsDecimal, Is.EqualTo(expectedAppreciationShares));
            Assert.That(transactionPage.SarAppreciationValueAsDecimal, Is.EqualTo(expectedAppreciationValue));
            Assert.That(transactionPage.SharesToDistributeAsDecimal, Is.EqualTo(expectedAppreciationShares - expectedSharesWithheld));
            Assert.That(transactionPage.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
            Assert.That(transactionPage.TotalTaxesDueAsDecimal, Is.EqualTo(expectedTaxesDue));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Exercised").ShareValueAsDecimal, Is.EqualTo(sharesToExercise));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Ordinary Income").CashValueAsDecimal, Is.EqualTo(expectedOrdinaryIncome));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Total Taxes Due").CashValueAsDecimal, Is.EqualTo(expectedTaxesDue));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Shares Withheld/Swapped").ShareValueAsDecimal, Is.EqualTo(expectedSharesWithheld));
            Assert.That(transactionPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Residual").CashValueAsDecimal, Is.EqualTo(expectedResidual));
            Assert.That(transactionPage.SecurityIssuanceRecords, Has.One.Items);
            Assert.That(transactionPage.SecurityIssuanceRecords.Single().IssuedShares, Is.EqualTo(expectedAppreciationShares - expectedSharesWithheld));
        }

        [Test]
        public void EditExerciseInBlackoutPeriod()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = TestTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.OneMonth, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            var transactionId = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedId();

            var blackoutPeriod = SecurityFactory.CreateBlackoutPeriod(GetNextName(), DateTime.Today.AddMonths(-3), DateTime.Today.AddMonths(3));
            ApiClient.CreateBlackout(security.Id, blackoutPeriod);

            EquityTransactionsList.Load();
            var transactionDetailsPage = EquityTransactionsList.OpenTransaction(award.AwardNumber);

            transactionDetailsPage.EnterSharesExercised(transactionDetailsPage.SharesExercisedAsDecimal - 50);
            transactionDetailsPage.Actions.Save();

            transactionDetailsPage.EnterExerciseDate(blackoutPeriod.BlackoutEnd.AddDays(1));
            transactionDetailsPage.Actions.Save();

            transactionDetailsPage.EnterExerciseDate(blackoutPeriod.BlackoutEnd.AddDays(-1));
            var alert = transactionDetailsPage.Actions.SaveExpectingError();
            Assert.That(alert.MessageText, Is.EqualTo(
                "The company is currently in a Blackout period that does not allow the exercise election selected."));
        }

        [TestCase(AwardType.NQSO, ExerciseStatus.Modeled)]
        [TestCase(AwardType.ISO, ExerciseStatus.Transacted)]
        [TestCase(AwardType.SSAR, ExerciseStatus.Modeled)]
        [TestCase(AwardType.CSAR, ExerciseStatus.Transacted)]
        [TestCase(AwardType.NQSO, ExerciseStatus.Settled)]
        [TestCase(AwardType.SSAR, ExerciseStatus.Settled)]
        public void NewExerciseOfZeroShares(AwardType awardType, ExerciseStatus exerciseStatus)
        {
            var award = AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(FixtureEntityBin.EquityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(0);
            NewOptionExercisePage.SelectExerciseMode(exerciseStatus);
            if (NewOptionExercisePage.GrantPricePaymentMethodDisplayed)
            {
                if (awardType == AwardType.SSAR)
                    NewOptionExercisePage.SelectGrantPricePaymentMethod("Other");
                else
                    NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            }
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            if (exerciseStatus == ExerciseStatus.Settled)
            {
                var alert = NewOptionExercisePage.SaveExerciseExpectingError();
                Assert.That(alert.MessageText, Is.EqualTo("An exercise of 0 shares cannot be saved in a settled status."));
            }
            else
            {
                var transactionDetails = NewOptionExercisePage.SaveExercise();
                Assert.That(transactionDetails.SharesExercisedAsDecimal, Is.Zero);
            }
        }

        [TestCase(AwardType.NQSO, ExerciseStatus.Modeled)]
        [TestCase(AwardType.ISO, ExerciseStatus.Transacted)]
        [TestCase(AwardType.SSAR, ExerciseStatus.Modeled)]
        [TestCase(AwardType.CSAR, ExerciseStatus.Transacted)]
        public void ChangingExerciseToZeroShares(AwardType awardType, ExerciseStatus exerciseStatus)
        {
            var award = (IStockOption)AwardFactory.CreateAward(awardType, FixtureEntityBin.EquityHolder.Id, FixtureEntityBin.Plan.Id, TestData.VestingTemplateId.OneMonth, null, DateTime.Today.AddMonths(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(award);
            exerciseSubmission.SharesToExercise = award.SharesGranted;
            exerciseSubmission.ExerciseStatus = exerciseStatus;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var transactionDetailsPage = new TransactionDetails(Driver, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail, SecuredPage).Load();
            transactionDetailsPage.Actions.Load();
            Assert.That(transactionDetailsPage.Actions.SaveEnabled, Is.True, "SaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAndExitEnabled, Is.True, "SaveAndExitEnabled");
            Assert.That(transactionDetailsPage.Actions.RecalculateAndSaveEnabled, Is.True, "RecalculateAndSaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAsSettledEnabled, Is.True, "SaveAsSettledEnabled");

            transactionDetailsPage.EnterSharesExercised(0);
            transactionDetailsPage.Actions.Load();
            Assert.That(transactionDetailsPage.Actions.SaveEnabled, Is.False, "SaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAndExitEnabled, Is.False, "SaveAndExitEnabled");
            Assert.That(transactionDetailsPage.Actions.RecalculateAndSaveEnabled, Is.True, "RecalculateAndSaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAsSettledEnabled, Is.False, "SaveAsSettledEnabled");

            transactionDetailsPage.EnterSharesExercised(1);
            transactionDetailsPage.Actions.Load();
            Assert.That(transactionDetailsPage.Actions.SaveEnabled, Is.True, "SaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAndExitEnabled, Is.True, "SaveAndExitEnabled");
            Assert.That(transactionDetailsPage.Actions.RecalculateAndSaveEnabled, Is.True, "RecalculateAndSaveEnabled");
            Assert.That(transactionDetailsPage.Actions.SaveAsSettledEnabled, Is.True, "SaveAsSettledEnabled");
        }
    }
}
