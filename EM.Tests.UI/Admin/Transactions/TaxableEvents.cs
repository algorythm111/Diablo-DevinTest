using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Components;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class TaxableEvents : BaseDiabloTest
    {
        Security security;
        StockIncentivePlan plan;
        PerformanceCycleParameter cycle;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(new DateTime(2017, 2, 13), 5, 110);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.AddAllTaxPaymentMethods().AddAllExercisePaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.AsOfDate = new DateTime(2015, 1, 10);
            equityHolder.BusinessAddress = null;
            equityHolder.ResidentialAddress = null;
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSSM)]
        public void TaxableEventSetToWHTC_TC32220(AwardType awardType)
        {
            var awardNumber = GetNextName();
            var taxItemName = TestData.TaxItem.Federal;
            var taxItemRate = 20m;
            var sharesGranted = 100;
            var grantDate = new DateTime(2016, 2, 11);
            var exerciseDate = new DateTime(2017, 2, 12);
            var vestingTemplateName = TestData.VestingTemplateName.OneYear;

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(grantDate),
                SharesGranted = sharesGranted.ToString(),
                GrantPrice = "10",
                VestingTemplate = vestingTemplateName,
                Plan = plan.PlanName,
                PerformanceCycle = cycle.CycleScheduleName,
            };
            grantManager.Create(awardType);
            var profile = grantManager.ActivateAndOpen();
            profile.EnterGrantNumber(awardNumber);

            if (awardType == AwardType.ISO)
            {
                profile.IsoTaxAsNqso.Select();
            }

            var taxEventItem = profile.GetTaxEvent(TransactionType.FullRSTax);
            if (taxEventItem != null)
            {
                taxEventItem.SelectElection(ElectionMethod.WithholdToCover);
                taxEventItem.SelectTaxPaymentMethod(TaxPaymentMethod.WithholdToCover);
                taxEventItem.SelectShareElection(ShareElectionMethod.HoldRemaining);
            }
            GrantDetailsActions.Save();

            TransactionDetails transactionDetails = null;

            if (awardType.IsBankingModel())
            {
                ProcessPerformanceEvents.Load().PerformanceBanking(awardNumber, 100);
                if (awardType.IsOptionGrant()) ProcessPerformanceEvents.Load().PerformanceNqVesting(awardNumber);
                grantManager.Open();
            }
            else if (awardType.IsMultiplierModel())
            {
                ProcessPerformanceEvents.Load().VestWithReleaseMultiplier(awardNumber, 100);
                transactionDetails = EquityTransactionsList.Load().OpenTransaction(awardNumber);
            }

            if (awardType.IsOptionGrant())
            {
                var newOptionExercise = GrantDetailsActions.NewOptionExercise();
                transactionDetails = newOptionExercise.SaveExercise(exerciseDate, sharesGranted, ExerciseStatus.Transacted, AwardPaymentMethod.CashCheck, TaxPaymentMethod.WithholdToCover);
            }
            else if (!awardType.IsPerformance())
            {
                ProcessRsEventsPage.Load().Process(awardNumber, RsEventTypes.VestWithRelease);
                transactionDetails = EquityTransactionsList.Load().OpenTransaction(awardNumber);
            }

            Assert.That(transactionDetails.TaxItems, Is.Empty);
            transactionDetails.AddTaxItem(taxItemName, TaxItemType.Rate, taxItemRate);

            switch (transactionDetails.UrlType)
            {
                case TransactionDetails.TransactionDetailsType.Detail:
                    var sharesWithheld = transactionDetails.ExerciseSettlementDetailsRecords.Single(x => x.Name == "Shares Withheld/Swapped").ShareValueAsDecimal;
                    Assert.That(sharesWithheld, Is.EqualTo(18));
                    Assert.That(transactionDetails.SharesToDistributeAsDecimal, Is.EqualTo(82));
                    break;
                case TransactionDetails.TransactionDetailsType.RSEvent:
                    Assert.That(transactionDetails.SharesWithheldForTaxesAsDecimal, Is.EqualTo(20));
                    break;
                case TransactionDetails.TransactionDetailsType.PerformanceEvent:
                    Assert.That(transactionDetails.SharesWithheldAsDecimal, Is.EqualTo(20));
                    Assert.That(transactionDetails.NetSharesIssuedAsDecimal, Is.EqualTo(80));
                    break;
            }
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSUB)]
        public void ProcessFullyVestedAward(AwardType awardType)
        {
            var awardNumber = GetNextName();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(DateTime.Today.AddMonths(-2)),
                SharesGranted = "25",
                GrantPrice = "105",
                Plan = TestData.PlanName.OptionPlan,
                VestingTemplate = TestData.VestingTemplateName.OneMonth,
                PerformanceCycle = TestData.PerformanceCycleName.OneMonthCycle,
            };
            grantManager.Create(awardType);
            grantManager.ActivateAndOpen().EnterGrantNumber(awardNumber).Actions.Save();

            new TaxableEventManager(Driver, SecuredPage).ProcessAllTaxableEvents(equityHolder.EquityHolderCode, awardType, awardNumber);

            EquityTransactionsList.Load().OpenTransaction(awardNumber);
        }
    }
}
