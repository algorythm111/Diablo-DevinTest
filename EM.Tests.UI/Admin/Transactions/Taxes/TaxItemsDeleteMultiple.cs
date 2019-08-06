using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions.Taxes
{
    public class TaxItemsDeleteMultiple : BaseDiabloTest
    {
        const int taxItemsNumber = 3;

        static readonly string sCountry = TestData.Country.UnitedStates;
        static readonly string sState = TestData.State.Maine;

        Security security;
        StockIncentivePlan plan;
        PerformanceCycleParameter cycle;
        EquityHolder equityHolder;
        List<TaxItem> apiTaxItems;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId);
            security.AddMarketPrices(DateTime.Today.AddDays(1), 7, 150);
            security.AddMarketPrices(DateTime.Today.AddYears(-1).AddMonths(1).AddDays(1), 7, 150);
            security.AddMarketPrices(DateTime.Today.AddYears(-1).AddDays(1), 7, 150);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.ResidentialAddress = CommonFactory.CreateAddress(AddressType.Residential, sState, sCountry);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            apiTaxItems = Enumerable.Range(0, taxItemsNumber).Select(i =>
            {
                var taxItem = TaxItemFactory.CreateTaxItem(equityHolder.ResidentialAddress.Country, equityHolder.ResidentialAddress.State);
                taxItem.AddRate(equityHolder.AsOfDate, 10.123456m);
                taxItem.Id = FixtureTemporaryEntities.CreateTaxItemAndSaveTransactions(taxItem);
                return taxItem;
            }).ToList();
        }

        [Priority(1)]

        // IStockOption
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]

        // RestrictedAward
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]

        // performance
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSUB)]

        // Bug 29392:UX - No tax items for CPSU transactions
        // [TestCase(AwardType.CPSUM)]
        // [TestCase(AwardType.CPSUB)]
        public void TransactionDetailsDeleteMultipleTaxItems_TC28075_TC28555(AwardType awardType)
        {
            TransactionDetails details = null;
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, cycle.Id, awardDate: DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();

            if (award.AwardType == AwardType.ISO)
            {
                var isoAward = (ISO)award;
                isoAward.TaxAsNQSO = true;
                award = isoAward;
            }
            log.Debug($"Creating award {awardType} ...");
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            if (award is PerformanceRestrictedAward)
            {
                if (award.AwardType.IsBankingModel())
                {
                    log.Debug("Processing PerformanceBanking event...");
                    var bankingModel = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
                    {
                        PerformanceFactor = 100,
                        PerformanceModel = PerformanceAwardType.Banking,
                        PerformanceEventType = PerformanceEventType.PerformanceBanking,
                        VestBeginDate = DateTime.Today.AddYears(-50),
                        VestEndDate = DateTime.Today.AddYears(50),
                        GrantTypes = new List<AwardType>() { awardType },
                    });
                    Assert.That(bankingModel.Awards.Select(x => x.AwardNumber), Does.Contain(award.AwardNumber), "Award is not available for Performance Banking");
                    bankingModel.Awards = bankingModel.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
                    ApiClient.ProcessPerformanceEvents(bankingModel, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100).CheckSuccess();
                }

                log.Debug("Processing VestWithRelease event...");
                var model = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
                {
                    PerformanceFactor = 100,
                    PerformanceModel = award.AwardType.IsBankingModel() ? PerformanceAwardType.Banking : PerformanceAwardType.Multiplier,
                    PerformanceEventType = award.AwardType.StripPerformanceAwardType() == AwardType.CPSU ? PerformanceEventType.CpsuPayoutWithRelease : PerformanceEventType.VestWithRelease,
                    VestBeginDate = DateTime.Today.AddYears(-50),
                    VestEndDate = DateTime.Today.AddYears(50),
                    GrantTypes = new List<AwardType>() { awardType },
                });
                Assert.That(model.Awards.Select(x => x.AwardNumber), Does.Contain(award.AwardNumber), "Award is not available for Vest With Release");
                model.Awards = model.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
                ApiClient.ProcessPerformanceEvents(model, award.AwardType.IsBankingModel() ? PerformanceAwardType.Banking : PerformanceAwardType.Multiplier, PerformanceEventType.VestWithRelease, 100).CheckSuccess();

                var filter = new Dictionary<string, List<string>>()
                {
                    { "grantNumber", new [] { award.AwardNumber }.ToList() }
                };
                var id = ApiClient.GetExercisesAndEvents(filter).Single().Id;
                details = new TransactionDetails(Driver, id, TransactionDetails.TransactionDetailsType.PerformanceEvent, SecuredPage);
            }
            // RSA, RSP, RSU
            else if (award is RestrictedAward)
            {
                log.Debug("Processing RS event...");
                var eventType = award.AwardType == AwardType.CRSU ? TaxEventType.CRSUPayoutWithRelease : TaxEventType.VestWithRelease;
                ApiClient.ProcessRestrictedAwardEvent(eventType, award.Id, award.AwardNumber, award.GrantDate.AddDays(1)).CheckSuccess();
                var filter = new Dictionary<string, List<string>>()
                {
                    { "grantNumber", new [] { award.AwardNumber }.ToList() }
                };
                var id = ApiClient.GetExercisesAndEvents(filter).Single().Id;
                details = new TransactionDetails(Driver, id, TransactionDetails.TransactionDetailsType.RSEvent, SecuredPage);
            }

            // PNQ
            if (award is PerformanceStockOption)
            {
                log.Debug("Processing PerformanceBanking...");
                var model = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
                {
                    PerformanceFactor = 100,
                    PerformanceModel = PerformanceAwardType.Banking,
                    PerformanceEventType = PerformanceEventType.PerformanceBanking,
                    VestBeginDate = DateTime.Today.AddYears(-50),
                    VestEndDate = DateTime.Today.AddYears(50),
                    GrantTypes = new List<AwardType>() { award.AwardType }
                });
                Assert.That(model.Awards.Select(x => x.AwardNumber), Does.Contain(award.AwardNumber), "Award is not available for Performance Banking");
                model.Awards = model.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
                ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100).CheckSuccess();

                log.Debug("Processing PerformanceNqVesting...");
                var nqVestingModel = ApiClient.GetPerformanceAwards(new ProcessPerfAwardFilters()
                {
                    PerformanceModel = PerformanceAwardType.Banking,
                    PerformanceEventType = PerformanceEventType.PerformanceNqVesting,
                    VestBeginDate = DateTime.Today.AddYears(-50),
                    VestEndDate = DateTime.Today.AddYears(50),
                });
                Assert.That(nqVestingModel.Awards.Select(x => x.AwardNumber), Does.Contain(award.AwardNumber), "Award is not available for Performance NQ Vesting");
                nqVestingModel.Awards = nqVestingModel.Awards.Where(x => x.AwardNumber == award.AwardNumber).ToList();
                ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 0).CheckSuccess();
            }

            // CSAR, CSAR, ISO, NQSO
            if (award is IStockOption)
            {
                log.Debug("Stock Option exercise...");
                var stockOptionAward = (IStockOption)ApiClient.GetAward(award.AwardType, award.Id);
                var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(stockOptionAward);
                exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
                exerciseSubmission.FMVforExerciseDate = stockOptionAward.GrantPrice + 100;
                exerciseSubmission.Id = TestTemporaryEntities.CreateExercise(exerciseSubmission);
                details = new TransactionDetails(Driver, exerciseSubmission.Id, TransactionDetails.TransactionDetailsType.Detail, SecuredPage);
            }

            Assume.That(details, Is.Not.Null);
            details.Reload();

            foreach (var apiTaxItem in apiTaxItems)
            {
                if (!details.TaxItems.Any(x => x.Item == apiTaxItem.Name))
                {
                    var taxItemName = apiTaxItem.Name;
                    var taxItemCode = apiTaxItem.TaxItemRates.Last().RateOrAmountCode;
                    var taxItemRate = apiTaxItem.TaxItemRates.Last().Rate;
                    details.AddTaxItem(taxItemName, taxItemCode, taxItemRate);
                }
            }

            var taxItems = details.TaxItems.Where(x => apiTaxItems.Any(y => y.Name == x.Item));
            Assert.That(taxItems, Has.Exactly(taxItemsNumber).Items);
            Assert.That(details.TaxItems.Sum(x => x.CostAsDecimal), Is.EqualTo(details.TotalTaxesDueAsDecimal).Within(taxItemsNumber));

            foreach (var apiTaxItem in apiTaxItems)
            {
                var pageTaxItem = details.TaxItems.Single(x => x.Item == apiTaxItem.Name).Focus();

                var itemName = pageTaxItem.Item;
                var itemAppliesTo = pageTaxItem.AppliesTo;
                var itemRate = pageTaxItem.RateAmountAsDecimal;
                var itemCost = pageTaxItem.CostAsDecimal;

                var reloadedDetails = pageTaxItem.Delete();

                if (award is IStockOption)
                {
                    var reloadedTaxItem = reloadedDetails.TaxItems.Single(x => x.Item == apiTaxItem.Name).Focus();
                    Assert.That(reloadedTaxItem.Item, Is.EqualTo(itemName));
                    Assert.That(reloadedTaxItem.RateAmountAsDecimal, Is.Zero);
                    Assert.That(reloadedTaxItem.CostAsDecimal, Is.Zero);
                    Assert.That(reloadedDetails.TaxItems.Sum(x => x.CostAsDecimal), Is.EqualTo(reloadedDetails.TotalTaxesDueAsDecimal));

                    var resavedDetails = reloadedDetails.Actions.Save();
                    var resavedTaxItem = resavedDetails.TaxItems.Single(x => x.Item == apiTaxItem.Name).Focus();
                    Assert.That(resavedTaxItem.Item, Is.EqualTo(itemName));
                    Assert.That(resavedTaxItem.RateAmountAsDecimal, Is.Zero);
                    Assert.That(resavedTaxItem.CostAsDecimal, Is.Zero);
                    Assert.That(resavedDetails.TaxItems.Sum(x => x.CostAsDecimal), Is.EqualTo(resavedDetails.TotalTaxesDueAsDecimal));
                }

                if (award is IRestrictedAward)
                {
                    Assert.That(reloadedDetails.TaxItems.Select(x => x.Item), Does.Not.Contain(itemName));
                    var resavedDetails = reloadedDetails.Actions.Save();
                    Assert.That(resavedDetails.TaxItems.Select(x => x.Item), Does.Not.Contain(itemName));
                }
            }

            details.Load();
            details.ReloadTaxItems();
            var reloadedTaxItems = details.TaxItems.Where(x => apiTaxItems.Any(y => y.Name == x.Item));
            Assert.That(reloadedTaxItems, Has.Exactly(taxItemsNumber).Items);
            Assert.That(reloadedTaxItems.Select(x => x.CostAsDecimal), Is.All.Not.Zero);
            Assert.That(reloadedTaxItems.Select(x => x.RateAmountAsDecimal), Is.All.Not.Zero);
        }
    }
}
