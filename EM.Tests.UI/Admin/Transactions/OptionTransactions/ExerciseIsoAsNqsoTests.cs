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

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExerciseIsoAsNqsoTests : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private EquityHolder equityHolder;
        private VestingTemplate vestingTemplate;
        private ISO award;
        private GrantDetailsProfile grantDetailsProfile;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.AddMarketPrices(DateTime.Today.AddDays(7), 14);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = security.SecurityName;
            plan.AddAllAllowedPaymentAndShareElectionMethods();
            plan.AddAllTaxPaymentMethods();
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            vestingTemplate = VestingTemplateFactory.CreateOneDay(security.SecurityName);
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            award = AwardFactory.CreateISO(equityHolder.Id, plan.Id, vestingTemplate.Id, DateTime.Today.AddDays(-2));
            award.TaxAsNQSO = true;
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }

        [TearDown]
        public void TearDown()
        {
            var exercises = ApiClient.GetExercisesForOption(award.Id);
            foreach (var exercise in exercises)
            {
                ApiClient.DeleteExercise(exercise.Id).CheckSuccess();
            }
        }

        [Priority(1)]
        [TestCaseSource(nameof(ExerciseIsoAsNqsoData))]
        public void ExerciseIsoAsNqso(int TC, ExerciseStatus exerciseMode, string awardPaymentMethod, int fmvDelta, decimal? salePrice,
            string taxPaymentMethod, bool attestation, decimal? fmvForSharePayment, bool sellRemaining)
        {
            DateTime exerciseDate = DateTime.Today;
            decimal sharesToExercise = 10;
            decimal fmv = award.GrantPrice + fmvDelta;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseMode);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.EnterFmvForExerciseDate(fmv);
            if (sellRemaining) exercisePage.SellRemaining();

            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (salePrice != null) exercisePage.EnterSalePrice((decimal)salePrice);
            if (fmvForSharePayment != null) exercisePage.EnterFmvForSharePayment((decimal)fmvForSharePayment);
            if (attestation) exercisePage.AttestationBox.Select();

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));
            var transactionDetails = exercisePage.SaveExercise();

            Assert.Multiple(() =>
            {
                Assert.That(transactionDetails.ExerciseDateAsDateTime, Is.EqualTo(exerciseDate));
                Assert.That(transactionDetails.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
                Assert.That(transactionDetails.ExerciseStatusAsEnum, Is.EqualTo(exerciseMode));
                Assert.That(transactionDetails.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
                Assert.That(transactionDetails.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));

                if (taxPaymentMethod != null) Assert.That(transactionDetails.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
                if (sellRemaining) Assert.That(transactionDetails.ShareElection, Does.Contain("Sell Remaining"));
            });
        }

        private static readonly object[] ExerciseIsoAsNqsoData = new object[]
        {
            new object[] { 17416, ExerciseStatus.Modeled, SoePayments.Cashless, 0, (decimal?)130, null, false, null, false },
            new object[] { 17417, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17418, ExerciseStatus.Modeled, SoePayments.FromAccount, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17419, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17420, ExerciseStatus.Modeled, SoePayments.Loan, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17421, ExerciseStatus.Modeled, SoePayments.Cashless, 0, (decimal?)90, null, false, null, false },
            new object[] { 17422, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17423, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17424, ExerciseStatus.Modeled, SoePayments.StockSwap, 0, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17425, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, null, SoePayments.FromAccount, false, null, false },
            new object[] { 17426, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, null, SoePayments.PayrollWithholding, false, null, false },
            new object[] { 17427, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, null, SoePayments.Loan, false, null, false },
            new object[] { 17428, ExerciseStatus.Modeled, SoePayments.Loan, 0, null, SoePayments.Loan, false, null, false },
            new object[] { 17429, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, (decimal?)140, SoePayments.SellToCover, false, null, false },
            new object[] { 17430, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, null, SoePayments.WithholdToCover, false, null, false },
            new object[] { 17431, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, null, SoePayments.StockSwap, true, null, false },
            new object[] { 17432, ExerciseStatus.Modeled, SoePayments.StockSwap, 0, null, SoePayments.PayrollWithholding, true, null, false },
            new object[] { 17433, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17434, ExerciseStatus.Modeled, SoePayments.FromAccount, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17435, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17436, ExerciseStatus.Modeled, SoePayments.Loan, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17437, ExerciseStatus.Modeled, SoePayments.Cashless, 20, (decimal?)140,  null, false, null, false },
            new object[] { 17438, ExerciseStatus.Modeled, SoePayments.SellToCover, 20, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17439, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17440, ExerciseStatus.Modeled, SoePayments.StockSwap, 20, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17441, ExerciseStatus.Modeled, SoePayments.CashOrCheck, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17442, ExerciseStatus.Modeled, SoePayments.FromAccount, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17443, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17444, ExerciseStatus.Modeled, SoePayments.Loan, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17445, ExerciseStatus.Modeled, SoePayments.Cashless, -20, (decimal?)125,  null, false, null, false },
            new object[] { 17446, ExerciseStatus.Modeled, SoePayments.SellToCover, -20, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17447, ExerciseStatus.Modeled, SoePayments.WithholdToCover, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17448, ExerciseStatus.Modeled, SoePayments.StockSwap, -20, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17449, ExerciseStatus.Transacted, SoePayments.Cashless, 0, (decimal?)130, null, false, null, false },
            new object[] { 17450, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17451, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17452, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17453, ExerciseStatus.Transacted, SoePayments.Loan, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17454, ExerciseStatus.Transacted, SoePayments.Cashless, 0, (decimal?)50, null, false, null, false },
            new object[] { 17455, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17456, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17457, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17458, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, null, SoePayments.FromAccount, false, null, false },
            new object[] { 17459, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, null, SoePayments.PayrollWithholding, false, null, false },
            new object[] { 17460, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, null, SoePayments.Loan, false, null, false },
            new object[] { 17461, ExerciseStatus.Transacted, SoePayments.Loan, 0, null, SoePayments.FromAccount, false, null, false },
            new object[] { 17462, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, (decimal?)140, SoePayments.SellToCover, false, null, false },
            new object[] { 17463, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, (decimal?)140, SoePayments.WithholdToCover, false, null, false },
            new object[] { 17464, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, null, SoePayments.StockSwap, true, (decimal?)30, false },
            new object[] { 17465, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17466, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17467, ExerciseStatus.Transacted, SoePayments.FromAccount, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17468, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17469, ExerciseStatus.Transacted, SoePayments.Loan, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17470, ExerciseStatus.Transacted, SoePayments.Cashless, 20, (decimal?)140,  null, false, null, false },
            new object[] { 17471, ExerciseStatus.Transacted, SoePayments.SellToCover, 20, (decimal?)135, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17472, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17473, ExerciseStatus.Transacted, SoePayments.StockSwap, 20, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17474, ExerciseStatus.Transacted, SoePayments.CashOrCheck, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17475, ExerciseStatus.Transacted, SoePayments.FromAccount, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17476, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17477, ExerciseStatus.Transacted, SoePayments.Loan, -20, null, SoePayments.WithholdToCover, false, (decimal?)25, false },
            new object[] { 17478, ExerciseStatus.Transacted, SoePayments.Cashless, -20, (decimal?)90, null, false, null, false },
            new object[] { 17479, ExerciseStatus.Transacted, SoePayments.SellToCover, -20, (decimal?)128, SoePayments.WithholdToCover, false, (decimal?)25, false },
            new object[] { 17480, ExerciseStatus.Transacted, SoePayments.WithholdToCover, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17481, ExerciseStatus.Transacted, SoePayments.StockSwap, -20, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17482, ExerciseStatus.Settled, SoePayments.Cashless, 0, (decimal?)140, null, false, null, false },
            new object[] { 17483, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17484, ExerciseStatus.Settled, SoePayments.FromAccount, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17485, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17486, ExerciseStatus.Settled, SoePayments.Loan, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17487, ExerciseStatus.Settled, SoePayments.Cashless, 0, (decimal?)90, null, false, null, false },
            new object[] { 17488, ExerciseStatus.Settled, SoePayments.SellToCover, 0, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17489, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, (decimal?)135, SoePayments.CashOrCheck, false, (decimal?)30, true },
            new object[] { 17490, ExerciseStatus.Settled, SoePayments.StockSwap, 0, null, SoePayments.CashOrCheck, true, null, false },
            new object[] { 17491, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.FromAccount, false, null, false },
            new object[] { 17492, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.PayrollWithholding, false, null, false },
            new object[] { 17493, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.Loan, false, null, false },
            new object[] { 17494, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17495, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, (decimal?)40, SoePayments.SellToCover, false, null, false },
            new object[] { 17496, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.WithholdToCover, false, null, false },
            new object[] { 17497, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, null, SoePayments.StockSwap, true, (decimal?)50, false },
            new object[] { 17498, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, null, SoePayments.WithholdToCover, false, (decimal?)50, false },//
            new object[] { 17499, ExerciseStatus.Settled, SoePayments.CashOrCheck, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17500, ExerciseStatus.Settled, SoePayments.FromAccount, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17501, ExerciseStatus.Settled, SoePayments.PayrollWithholding , 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17502, ExerciseStatus.Settled, SoePayments.Loan, 20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17503, ExerciseStatus.Settled, SoePayments.Cashless, 20, (decimal?)140,  null, false, null, false },
            new object[] { 17504, ExerciseStatus.Settled, SoePayments.SellToCover, 20, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17505, ExerciseStatus.Settled, SoePayments.WithholdToCover, 20, null, SoePayments.CashOrCheck, false, (decimal?)50, false },
            new object[] { 17506, ExerciseStatus.Settled, SoePayments.StockSwap, 20, null, SoePayments.CashOrCheck, true, (decimal?)50, false },
            new object[] { 17507, ExerciseStatus.Settled, SoePayments.CashOrCheck, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17508, ExerciseStatus.Settled, SoePayments.FromAccount, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17509, ExerciseStatus.Settled, SoePayments.PayrollWithholding, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17510, ExerciseStatus.Settled, SoePayments.Loan, -20, null, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17511, ExerciseStatus.Settled, SoePayments.Cashless, -20, (decimal?)140,  null, false, null, false },
            new object[] { 17512, ExerciseStatus.Settled, SoePayments.SellToCover, -20, (decimal?)140, SoePayments.CashOrCheck, false, null, false },
            new object[] { 17513, ExerciseStatus.Settled, SoePayments.WithholdToCover, -20, null, SoePayments.CashOrCheck, false, (decimal?)50, false },
            new object[] { 17514, ExerciseStatus.Settled, SoePayments.StockSwap, -20, null, SoePayments.CashOrCheck, true, (decimal?)25, false },
        };
    }
}