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
    public class ExerciseIsoTests : BaseDiabloTest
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

        [Test]
        [Priority(2)]
        public void ISOExercisePaymentMethodsIncludeNone_TC31870()
        {
            grantDetailsProfile.Load();
            var page = GrantDetailsActions.NewOptionExercise();
            Assert.That(page.TaxesDuePaymentMethods, Does.Contain("None"));
        }

        [Priority(1)]
        [TestCaseSource(nameof(ExerciseIsoData))]
        public void ExerciseIso(int TC, ExerciseStatus exerciseStatus, string awardPaymentMethod, string exSw,
            int fmvDelta, string taxPaymentMethod, bool attestation, decimal? salePrice, decimal? fmvForSharePayment)
        {
            DateTime exerciseDate = DateTime.Today;
            int sharesToExercise = 5;
            decimal fmv = award.GrantPrice + fmvDelta;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(exerciseDate);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseStatus);
            exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.EnterFmvForExerciseDate(fmv);

            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (salePrice != null) exercisePage.EnterSalePrice((decimal)salePrice);
            if (fmvForSharePayment != null) exercisePage.EnterFmvForSharePayment((decimal)fmvForSharePayment);
            if (attestation) exercisePage.AttestationBox.Select();
            if (exSw != null) exercisePage.SetSurrenderShares(10);

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));
            var details = exercisePage.SaveExercise();

            Assert.Multiple(() =>
            {
                Assert.That(details.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
                Assert.That(details.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
                Assert.That(details.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
                Assert.That(details.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));

                if (taxPaymentMethod != null) Assert.That(details.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
                if (exSw != null) Assert.That(details.StockSwapPaymentMethod, Is.EqualTo(exSw));
            });
        }

        private static readonly object[] ExerciseIsoData = new object[]
        {
            new object[] { 17318, ExerciseStatus.Modeled, SoePayments.CashOrCheck, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17319, ExerciseStatus.Modeled, SoePayments.FromAccount, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17320, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17321, ExerciseStatus.Modeled, SoePayments.Loan, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17322, ExerciseStatus.Modeled, SoePayments.Cashless, null, 0, null, false, (decimal?)125, null  },
            new object[] { 17323, ExerciseStatus.Modeled, SoePayments.SellToCover, null, 0, SoePayments.CashOrCheck, false, (decimal?)130, null },
            new object[] { 17324, ExerciseStatus.Modeled, SoePayments.WithholdToCover, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17325, ExerciseStatus.Modeled, SoePayments.StockSwap, null, 0, SoePayments.CashOrCheck, true, null, (decimal?)130 },
            new object[] { 17326, ExerciseStatus.Modeled, SoePayments.CashOrCheck, null, 0, SoePayments.FromAccount, false, null, null },
            new object[] { 17327, ExerciseStatus.Modeled, SoePayments.FromAccount, null, 0, SoePayments.PayrollWithholding, false, null, null },
            new object[] { 17328, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, null, 0, SoePayments.Loan, false, null, null },
            new object[] { 17329, ExerciseStatus.Modeled, SoePayments.Loan, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17330, ExerciseStatus.Modeled, SoePayments.SellToCover, null, 0, SoePayments.SellToCover, false, (decimal?)130, null },
            new object[] { 17331, ExerciseStatus.Modeled, SoePayments.SellToCover, null, 0, SoePayments.WithholdToCover, false, (decimal?)130, null },
            new object[] { 17332, ExerciseStatus.Modeled, SoePayments.WithholdToCover, null, 0, SoePayments.StockSwap, true, null, null },
            new object[] { 17333, ExerciseStatus.Modeled, SoePayments.StockSwap, null, 0, SoePayments.CashOrCheck, true, null, null },
            new object[] { 17334, ExerciseStatus.Modeled, SoePayments.CashOrCheck, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17335, ExerciseStatus.Modeled, SoePayments.FromAccount, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17336, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17337, ExerciseStatus.Modeled, SoePayments.Loan, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17338, ExerciseStatus.Modeled, SoePayments.Cashless, null, 20, null, false, (decimal?)125, null  },
            new object[] { 17339, ExerciseStatus.Modeled, SoePayments.SellToCover, null, 20, SoePayments.CashOrCheck, false, (decimal?)150, null },
            new object[] { 17340, ExerciseStatus.Modeled, SoePayments.WithholdToCover, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17341, ExerciseStatus.Modeled, SoePayments.StockSwap, null, 20, SoePayments.CashOrCheck, true, null, null },
            new object[] { 17342, ExerciseStatus.Modeled, SoePayments.CashOrCheck, null, -20, SoePayments.FromAccount, false, null, null  },
            new object[] { 17343, ExerciseStatus.Modeled, SoePayments.FromAccount, null, -20, SoePayments.PayrollWithholding, false, null, null  },
            new object[] { 17344, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, null, -20, SoePayments.Loan, false, null, null  },
            new object[] { 17345, ExerciseStatus.Modeled, SoePayments.Loan, null, -20, SoePayments.CashOrCheck, false, null, null  },
            new object[] { 17346, ExerciseStatus.Modeled, SoePayments.Cashless, null, -20, null, false, (decimal?)130, null },
            new object[] { 17347, ExerciseStatus.Modeled, SoePayments.SellToCover, null, -20, SoePayments.WithholdToCover, false, (decimal?)150, null  },
            new object[] { 17348, ExerciseStatus.Modeled, SoePayments.WithholdToCover, null, -20, SoePayments.StockSwap, true, null, null  },
            new object[] { 17349, ExerciseStatus.Modeled, SoePayments.StockSwap, null, -20, SoePayments.CashOrCheck, true, null, null  },
            new object[] { 17350, ExerciseStatus.Transacted, SoePayments.Cashless, null, 0, null, false, (decimal?)30, null },
            new object[] { 17351, ExerciseStatus.Transacted, SoePayments.CashOrCheck, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17352, ExerciseStatus.Transacted, SoePayments.FromAccount, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17353, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17354, ExerciseStatus.Transacted, SoePayments.Loan, null, 0, SoePayments.Loan, false, null, null },
            new object[] { 17355, ExerciseStatus.Transacted, SoePayments.Cashless, null, 0, null, false, (decimal?)25, null },
            new object[] { 17356, ExerciseStatus.Transacted, SoePayments.SellToCover, null, 0, SoePayments.CashOrCheck, false, (decimal?)25, null },
            new object[] { 17357, ExerciseStatus.Transacted, SoePayments.WithholdToCover, null, 0, SoePayments.CashOrCheck, false, null, (decimal?)30 },
            new object[] { 17358, ExerciseStatus.Transacted, SoePayments.StockSwap, null, 0, SoePayments.CashOrCheck, true, null, (decimal?)30 },
            new object[] { 17359, ExerciseStatus.Transacted, SoePayments.CashOrCheck, null, 0, SoePayments.FromAccount, false, null, null },
            new object[] { 17360, ExerciseStatus.Transacted, SoePayments.FromAccount, null, 0, SoePayments.PayrollWithholding, false, null, null },
            new object[] { 17361, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, null, 0, SoePayments.WithholdToCover, false, null, (decimal?)5 },
            new object[] { 17362, ExerciseStatus.Transacted, SoePayments.Loan, null, 0, SoePayments.FromAccount, false, null, null },
            new object[] { 17363, ExerciseStatus.Transacted, SoePayments.Cashless, null, 0, null, false, (decimal?)25, null },
            new object[] { 17364, ExerciseStatus.Transacted, SoePayments.SellToCover, null, 0, SoePayments.WithholdToCover, false, (decimal?)25, (decimal?)30 },
            new object[] { 17365, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, null, 0, SoePayments.StockSwap, true, null, (decimal?)30 },
            new object[] { 17366, ExerciseStatus.Transacted, SoePayments.StockSwap, "Surrender", 0, SoePayments.FromAccount, false, null, (decimal?)30 },
            new object[] { 17367, ExerciseStatus.Transacted, SoePayments.CashOrCheck, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17368, ExerciseStatus.Transacted, SoePayments.FromAccount, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17369, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17370, ExerciseStatus.Transacted, SoePayments.Loan, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17371, ExerciseStatus.Transacted, SoePayments.Cashless, null, 20, null, false, (decimal?)125, null },
            new object[] { 17372, ExerciseStatus.Transacted, SoePayments.SellToCover, null, 20, SoePayments.CashOrCheck, false, (decimal?)150, null },
            new object[] { 17373, ExerciseStatus.Transacted, SoePayments.WithholdToCover, null, 20, SoePayments.CashOrCheck, false, null, (decimal?)30 },
            new object[] { 17374, ExerciseStatus.Transacted, SoePayments.StockSwap, null, 20, SoePayments.CashOrCheck, true, null, (decimal?)50 },
            new object[] { 17375, ExerciseStatus.Transacted, SoePayments.CashOrCheck, null, -20, SoePayments.FromAccount, false, null, null },
            new object[] { 17376, ExerciseStatus.Transacted, SoePayments.FromAccount, null, -20, SoePayments.PayrollWithholding, false, null, null },
            new object[] { 17377, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, null, -20, SoePayments.Loan, false, null, null },
            new object[] { 17378, ExerciseStatus.Transacted, SoePayments.Loan, null, -20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17379, ExerciseStatus.Transacted, SoePayments.Cashless, null, -20, null, false, (decimal?)125, null },
            new object[] { 17380, ExerciseStatus.Transacted, SoePayments.SellToCover, null, -20, SoePayments.WithholdToCover, false, (decimal?)25, (decimal?)30 },
            new object[] { 17381, ExerciseStatus.Transacted, SoePayments.WithholdToCover, null, -20, SoePayments.StockSwap, true, null, (decimal?)10 },
            new object[] { 17382, ExerciseStatus.Transacted, SoePayments.StockSwap, null, -20, SoePayments.FromAccount, true, null, (decimal?)10 },
            new object[] { 17383, ExerciseStatus.Settled, SoePayments.Cashless, null, 0, null, false, (decimal?)125, null },
            new object[] { 17384, ExerciseStatus.Settled, SoePayments.CashOrCheck, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17385, ExerciseStatus.Settled, SoePayments.FromAccount, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17386, ExerciseStatus.Settled, SoePayments.PayrollWithholding, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17387, ExerciseStatus.Settled, SoePayments.Loan, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17388, ExerciseStatus.Settled, SoePayments.Cashless, null, 0, null, false, (decimal?)25, null },
            new object[] { 17389, ExerciseStatus.Settled, SoePayments.SellToCover, null, 0, SoePayments.CashOrCheck, false, (decimal?)150, null },
            new object[] { 17390, ExerciseStatus.Settled, SoePayments.WithholdToCover, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17391, ExerciseStatus.Settled, SoePayments.StockSwap, null, 0, SoePayments.CashOrCheck, true, null, null },
            new object[] { 17392, ExerciseStatus.Settled, SoePayments.CashOrCheck, null, 0, SoePayments.FromAccount, false, null, null },
            new object[] { 17393, ExerciseStatus.Settled, SoePayments.FromAccount, null, 0, SoePayments.PayrollWithholding, false, null, null },
            new object[] { 17394, ExerciseStatus.Settled, SoePayments.PayrollWithholding, null, 0, SoePayments.Loan, false, null, null },
            new object[] { 17395, ExerciseStatus.Settled, SoePayments.Loan, null, 0, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17396, ExerciseStatus.Settled, SoePayments.SellToCover, null, 0, SoePayments.SellToCover, false, (decimal?)150, null },
            new object[] { 17397, ExerciseStatus.Settled, SoePayments.SellToCover, null, 0, SoePayments.WithholdToCover, false, (decimal?)150, null },
            new object[] { 17398, ExerciseStatus.Settled, SoePayments.WithholdToCover, null, 0, SoePayments.StockSwap, true, null, null },
            new object[] { 17399, ExerciseStatus.Settled, SoePayments.StockSwap, null, 0, SoePayments.WithholdToCover, true, null, null },
            new object[] { 17400, ExerciseStatus.Settled, SoePayments.CashOrCheck, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17401, ExerciseStatus.Settled, SoePayments.FromAccount, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17402, ExerciseStatus.Settled, SoePayments.PayrollWithholding, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17403, ExerciseStatus.Settled, SoePayments.Loan, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17404, ExerciseStatus.Settled, SoePayments.Cashless, null, 20, null, false, (decimal?)125, null },
            new object[] { 17405, ExerciseStatus.Settled, SoePayments.SellToCover, null, 20, SoePayments.CashOrCheck, false, (decimal?)150, null },
            new object[] { 17406, ExerciseStatus.Settled, SoePayments.WithholdToCover, null, 20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17407, ExerciseStatus.Settled, SoePayments.StockSwap, null, 20, SoePayments.CashOrCheck, true, null, null },
            new object[] { 17408, ExerciseStatus.Settled, SoePayments.CashOrCheck, null, -20, SoePayments.FromAccount, false, null, null },
            new object[] { 17409, ExerciseStatus.Settled, SoePayments.FromAccount, null, -20, SoePayments.PayrollWithholding, false, null, null },
            new object[] { 17410, ExerciseStatus.Settled, SoePayments.PayrollWithholding, null, -20, SoePayments.Loan, false, null, null },
            new object[] { 17411, ExerciseStatus.Settled, SoePayments.Loan, null, -20, SoePayments.CashOrCheck, false, null, null },
            new object[] { 17412, ExerciseStatus.Settled, SoePayments.Cashless, null, -20, null, false, (decimal?)125, null },
            new object[] { 17413, ExerciseStatus.Settled, SoePayments.SellToCover, null, -20, SoePayments.WithholdToCover, false, (decimal?)150, null },
            new object[] { 17414, ExerciseStatus.Settled, SoePayments.WithholdToCover, null, -20, SoePayments.StockSwap, true, null, null },
            new object[] { 17415, ExerciseStatus.Settled, SoePayments.StockSwap, null, -20, SoePayments.CashOrCheck, true, null, null }
        };
    }
}
