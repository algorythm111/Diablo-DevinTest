using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;
using EM.BusinessLogic.Awards.Enums;

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExercisePnqTests : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private VestingTemplate vestingTemplate;
        private PerformanceCycleParameter performanceCycle;
        private PNQ award;
        private GrantDetailsProfile grantDetailsProfile;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(2), 62);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            vestingTemplate = VestingTemplateFactory.CreateOneMonth(security.SecurityName);
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            performanceCycle = PerformanceCycleFactory.CreatePerformanceCycleOneMonth(plan, plan.PlanName);
            performanceCycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(performanceCycle);

            award = AwardFactory.CreatePNQ(equityHolder.Id, plan.Id, vestingTemplate.Id, performanceCycle.Id, DateTime.Today.AddMonths(-3));
            award.AwardNumber = "ExPnq_" + StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            var filter = TransactionFactory.GetProcessPerfAwardFilters(award, PerformanceEventType.PerformanceBanking, 100);
            var model = ApiClient.GetPerformanceAwards(filter);
            ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100).CheckSuccess();
            ApiClient.ProcessPerformanceEvents(model, PerformanceAwardType.Banking, PerformanceEventType.PerformanceNqVesting, 0).CheckSuccess();
        }

        [SetUp]
        public void SetUp()
        {
            var exercises = ApiClient.GetExercisesForOption(award.Id);
            foreach (var exercise in exercises)
            {
                ApiClient.DeleteExercise(exercise.Id).CheckSuccess();
            }
        }

        [Priority(1)]
        [TestCase(17815, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17816, ExerciseStatus.Modeled, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17817, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17818, ExerciseStatus.Modeled, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17819, ExerciseStatus.Modeled, SoePayments.Cashless, 0, null, 100, false, null)]
        [TestCase(17820, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, 99, false, null)]
        [TestCase(17821, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17822, ExerciseStatus.Modeled, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17823, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null)]
        [TestCase(17824, ExerciseStatus.Modeled, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null)]
        [TestCase(17825, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null)]
        [TestCase(17826, ExerciseStatus.Modeled, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17827, ExerciseStatus.Modeled, SoePayments.Cashless, 0, null, 10, false, null)]
        [TestCase(17828, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.SellToCover, 99, false, null)]
        [TestCase(17829, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, 99, false, null)]
        [TestCase(17830, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, null)]
        [TestCase(17831, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17832, ExerciseStatus.Modeled, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17833, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17834, ExerciseStatus.Modeled, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17835, ExerciseStatus.Modeled, SoePayments.Cashless, 20, null, 99, false, null)]
        [TestCase(17836, ExerciseStatus.Modeled, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, 99, false, null)]
        [TestCase(17837, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17838, ExerciseStatus.Modeled, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17839, ExerciseStatus.Modeled, SoePayments.CashOrCheck, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17840, ExerciseStatus.Modeled, SoePayments.FromAccount, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17841, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17842, ExerciseStatus.Modeled, SoePayments.Loan, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17843, ExerciseStatus.Modeled, SoePayments.Cashless, -20, null, 99, false, null)]
        [TestCase(17844, ExerciseStatus.Modeled, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, 99, false, null)]
        [TestCase(17845, ExerciseStatus.Modeled, SoePayments.WithholdToCover, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17846, ExerciseStatus.Modeled, SoePayments.StockSwap, -20, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17847, ExerciseStatus.Transacted, SoePayments.Cashless, 0, null, 1, false, null)]
        [TestCase(17848, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17849, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17850, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17851, ExerciseStatus.Transacted, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17852, ExerciseStatus.Transacted, SoePayments.Cashless, 0, null, 190, false, null)]
        [TestCase(17853, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, 20, false, null)]
        [TestCase(17854, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, 20)]
        [TestCase(17855, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17856, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null)]
        [TestCase(17857, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null)]
        [TestCase(17858, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null)]
        [TestCase(17859, ExerciseStatus.Transacted, SoePayments.Loan, 0, SoePayments.Loan, null, false, null)]
        [TestCase(17860, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.SellToCover, 20, false, null)]
        [TestCase(17861, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, 20, false, null)]
        [TestCase(17862, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, null)]
        [TestCase(17863, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17864, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17865, ExerciseStatus.Transacted, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17866, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17867, ExerciseStatus.Transacted, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17868, ExerciseStatus.Transacted, SoePayments.Cashless, 20, null, 1, false, null)]
        [TestCase(17869, ExerciseStatus.Transacted, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, 120, false, null)]
        [TestCase(17870, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17871, ExerciseStatus.Transacted, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17872, ExerciseStatus.Transacted, SoePayments.CashOrCheck, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17873, ExerciseStatus.Transacted, SoePayments.FromAccount, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17874, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17875, ExerciseStatus.Transacted, SoePayments.Loan, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17876, ExerciseStatus.Transacted, SoePayments.Cashless, -20, null, 1, false, null)]
        [TestCase(17877, ExerciseStatus.Transacted, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, 220, false, null)]
        [TestCase(17878, ExerciseStatus.Transacted, SoePayments.WithholdToCover, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17879, ExerciseStatus.Transacted, SoePayments.StockSwap, -20, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17880, ExerciseStatus.Settled, SoePayments.Cashless, 0, null, 99, false, null)]
        [TestCase(17881, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17882, ExerciseStatus.Settled, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17883, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17884, ExerciseStatus.Settled, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17885, ExerciseStatus.Settled, SoePayments.Cashless, 20, null, 99, false, null)]
        [TestCase(17886, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, 120, false, null)]
        [TestCase(17887, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17888, ExerciseStatus.Settled, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, 20)]
        [TestCase(17889, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null)]
        [TestCase(17890, ExerciseStatus.Settled, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null)]
        [TestCase(17891, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null)]
        [TestCase(17892, ExerciseStatus.Settled, SoePayments.Loan, 0, SoePayments.Loan, null, false, null)]
        [TestCase(17893, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.SellToCover, 120, false, null)]
        [TestCase(17894, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, 120, false, null)]
        [TestCase(17895, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, null)]
        [TestCase(17896, ExerciseStatus.Settled, SoePayments.StockSwap, 0, SoePayments.Loan, null, true, null)]
        [TestCase(17897, ExerciseStatus.Settled, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17898, ExerciseStatus.Settled, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17899, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17900, ExerciseStatus.Settled, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17901, ExerciseStatus.Settled, SoePayments.Cashless, 20, null, 99, false, null)]
        [TestCase(17902, ExerciseStatus.Settled, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, 120, false, null)]
        [TestCase(17903, ExerciseStatus.Settled, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17904, ExerciseStatus.Settled, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, null)]
        [TestCase(17905, ExerciseStatus.Settled, SoePayments.CashOrCheck, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17906, ExerciseStatus.Settled, SoePayments.FromAccount, -20, SoePayments.PayrollWithholding, null, false, null)]
        [TestCase(17907, ExerciseStatus.Settled, SoePayments.PayrollWithholding, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17908, ExerciseStatus.Settled, SoePayments.Loan, -20, SoePayments.Loan, null, false, null)]
        [TestCase(17909, ExerciseStatus.Settled, SoePayments.Cashless, -20, null, 99, false, null)]
        [TestCase(17910, ExerciseStatus.Settled, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, 120, false, null)]
        [TestCase(17911, ExerciseStatus.Settled, SoePayments.WithholdToCover, -20, SoePayments.CashOrCheck, null, false, null)]
        [TestCase(17912, ExerciseStatus.Settled, SoePayments.StockSwap, -20, SoePayments.CashOrCheck, null, true, null)]
        public void ExercisePnq(int TC, ExerciseStatus exerciseStatus, string awardPaymentMethod, int fmvDelta,
            string taxPaymentMethod, int? salePrice, bool attestation, int? fmvForSharePayment)
        {
            DateTime exerciseDate = DateTime.Today;
            decimal sharesToExercise = 10;
            decimal fmv = award.GrantPrice + fmvDelta;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.EnterFmvForExerciseDate(fmv);
            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (salePrice != null) exercisePage.EnterSalePrice((int)salePrice);
            if (fmvForSharePayment != null) exercisePage.EnterFmvForSharePayment((int)fmvForSharePayment);
            if (attestation) exercisePage.AttestationBox.Select();

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));
            var transactionDetails = exercisePage.SaveExercise();

            Assert.Multiple(() =>
            {
                Assert.That(transactionDetails.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
                if (taxPaymentMethod != null) Assert.That(transactionDetails.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
                Assert.That(transactionDetails.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
                Assert.That(transactionDetails.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
                Assert.That(transactionDetails.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
            });
        }
    }
}
