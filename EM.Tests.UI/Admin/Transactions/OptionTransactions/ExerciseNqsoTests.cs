using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Details;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class ExerciseNqsoTests : BaseDiabloTest
    {
        private Security security;
        private StockIncentivePlan plan;
        private VestingTemplate vestingTemplate;
        private EquityHolder equityHolder;
        private NQSO award;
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

            vestingTemplate = VestingTemplateFactory.CreateOneDay(security.SecurityName);
            vestingTemplate.Id = FixtureTemporaryEntities.CreateVestingTemplate(vestingTemplate);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, vestingTemplate.Id, DateTime.Today.AddDays(-2));
            award.AwardNumber = $"ExNqso_{StaticRandom.GetString()}";
            award.SharesGranted = 200;
            award.GrantPrice = 100;
            award.OptionExpirationDate = DateTime.Now.AddYears(5);
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);
            grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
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

        private static readonly object[] ExerciseNqsoData =
        {
            new object[] { 17515, ExerciseStatus.Modeled, SoePayments.Cashless, 0, null, (decimal?)99, false, null },
            new object[] { 17516, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17517, ExerciseStatus.Modeled, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17518, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17519, ExerciseStatus.Modeled, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17520, ExerciseStatus.Modeled, SoePayments.Cashless, 0, null, (decimal?)99, false, null },
            new object[] { 17521, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, (decimal?)130, false, null },
            new object[] { 17522, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17523, ExerciseStatus.Modeled, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null },
            new object[] { 17524, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null },
            new object[] { 17525, ExerciseStatus.Modeled, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null },
            new object[] { 17526, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null },
            new object[] { 17527, ExerciseStatus.Modeled, SoePayments.Loan, 0, SoePayments.Loan, null, false, null },
            new object[] { 17528, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.SellToCover, (decimal?)120, false, null },
            new object[] { 17529, ExerciseStatus.Modeled, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, (decimal?)120, false, null },
            new object[] { 17530, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, null },
            new object[] { 17531, ExerciseStatus.Modeled, SoePayments.StockSwap, 0, SoePayments.Loan, null, true, null },
            new object[] { 17532, ExerciseStatus.Modeled, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17533, ExerciseStatus.Modeled, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17534, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17535, ExerciseStatus.Modeled, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17536, ExerciseStatus.Modeled, SoePayments.Cashless, 20, null, (decimal?)99, false, null },
            new object[] { 17537, ExerciseStatus.Modeled, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, (decimal?)120, false, null },
            new object[] { 17538, ExerciseStatus.Modeled, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17539, ExerciseStatus.Modeled, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, null },
            new object[] { 17540, ExerciseStatus.Modeled, SoePayments.CashOrCheck, -20, SoePayments.CashOrCheck, null, false, null},
            new object[] { 17541, ExerciseStatus.Modeled, SoePayments.FromAccount, -20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17542, ExerciseStatus.Modeled, SoePayments.PayrollWithholding, -20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17543, ExerciseStatus.Modeled, SoePayments.Loan, -20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17544, ExerciseStatus.Modeled, SoePayments.Cashless, -20, null, (decimal?)99, false, null },
            new object[] { 17545, ExerciseStatus.Modeled, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, (decimal?)120, false, null },
            new object[] { 17546, ExerciseStatus.Modeled, SoePayments.WithholdToCover, -20, SoePayments.StockSwap, null, true, (decimal?)20 },
            new object[] { 17547, ExerciseStatus.Modeled, SoePayments.StockSwap, -20, SoePayments.CashOrCheck, null, true, null },
            new object[] { 17548, ExerciseStatus.Transacted, SoePayments.Cashless, 0, null, (decimal?)99, false, null},
            new object[] { 17549, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17550, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17551, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17552, ExerciseStatus.Transacted, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17553, ExerciseStatus.Transacted, SoePayments.Cashless, 0, null, (decimal?)199, false, null },
            new object[] { 17554, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, (decimal?)20, false, null },
            new object[] { 17555, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17556, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null },
            new object[] { 17557, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null },
            new object[] { 17558, ExerciseStatus.Transacted, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null },
            new object[] { 17559, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null },
            new object[] { 17560, ExerciseStatus.Transacted, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17561, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.SellToCover, (decimal?)199, false, null },
            new object[] { 17562, ExerciseStatus.Transacted, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, (decimal?)199, false, null },
            new object[] { 17563, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, (decimal?)20 },
            new object[] { 17564, ExerciseStatus.Transacted, SoePayments.StockSwap, 0, SoePayments.FromAccount, null, true, null },
            new object[] { 17565, ExerciseStatus.Transacted, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17566, ExerciseStatus.Transacted, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17567, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17568, ExerciseStatus.Transacted, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17569, ExerciseStatus.Transacted, SoePayments.Cashless, 20, null, (decimal?)99, false, null },
            new object[] { 17570, ExerciseStatus.Transacted, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, (decimal?)199, false, null },
            new object[] { 17571, ExerciseStatus.Transacted, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17572, ExerciseStatus.Transacted, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, (decimal?)99 },
            new object[] { 17573, ExerciseStatus.Transacted, SoePayments.CashOrCheck, -20, SoePayments.FromAccount, null, false, null },
            new object[] { 17574, ExerciseStatus.Transacted, SoePayments.FromAccount, -20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17575, ExerciseStatus.Transacted, SoePayments.PayrollWithholding, -20, SoePayments.Loan, null, false, null },
            new object[] { 17576, ExerciseStatus.Transacted, SoePayments.Loan, -20, SoePayments.CashOrCheck, null, false, null },
            new object[] { 17577, ExerciseStatus.Transacted, SoePayments.Cashless, -20, null, (decimal?)99, false, null },
            new object[] { 17578, ExerciseStatus.Transacted, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, (decimal?)199, false, null },
            new object[] { 17579, ExerciseStatus.Transacted, SoePayments.WithholdToCover, -20, SoePayments.StockSwap, null, true, (decimal?)1 },
            new object[] { 17580, ExerciseStatus.Transacted, SoePayments.StockSwap, -20, SoePayments.CashOrCheck, null, true, null },
            new object[] { 17581, ExerciseStatus.Settled, SoePayments.Cashless, 0, null, (decimal?)120, false, null },
            new object[] { 17582, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17583, ExerciseStatus.Settled, SoePayments.FromAccount, 0, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17584, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 0, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17585, ExerciseStatus.Settled, SoePayments.Loan, 0, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17586, ExerciseStatus.Settled, SoePayments.Cashless, 0, null, (decimal?)220, false, null },
            new object[] { 17587, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.CashOrCheck, (decimal?)199, false, null  },
            new object[] { 17588, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17589, ExerciseStatus.Settled, SoePayments.StockSwap, 0, SoePayments.CashOrCheck, null, true, null  },
            new object[] { 17590, ExerciseStatus.Settled, SoePayments.CashOrCheck, 0, SoePayments.FromAccount, null, false, null },
            new object[] { 17591, ExerciseStatus.Settled, SoePayments.FromAccount, 0, SoePayments.PayrollWithholding, null, false, null  },
            new object[] { 17592, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 0, SoePayments.Loan, null, false, null  },
            new object[] { 17593, ExerciseStatus.Settled, SoePayments.Loan, 0, SoePayments.FromAccount, null, false, null },
            new object[] { 17594, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.SellToCover, (decimal?)199, false, null  },
            new object[] { 17595, ExerciseStatus.Settled, SoePayments.SellToCover, 0, SoePayments.WithholdToCover, (decimal?)199, false, null  },
            new object[] { 17596, ExerciseStatus.Settled, SoePayments.WithholdToCover, 0, SoePayments.StockSwap, null, true, null  },
            new object[] { 17597, ExerciseStatus.Settled, SoePayments.StockSwap, 0, SoePayments.StockSwap, null, true, null  },
            new object[] { 17598, ExerciseStatus.Settled, SoePayments.CashOrCheck, 20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17599, ExerciseStatus.Settled, SoePayments.FromAccount, 20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17600, ExerciseStatus.Settled, SoePayments.PayrollWithholding, 20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17601, ExerciseStatus.Settled, SoePayments.Loan, 20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17602, ExerciseStatus.Settled, SoePayments.Cashless, 20, null, (decimal?)20, false, null   },
            new object[] { 17603, ExerciseStatus.Settled, SoePayments.SellToCover, 20, SoePayments.CashOrCheck, (decimal?)199, false, null  },
            new object[] { 17604, ExerciseStatus.Settled, SoePayments.WithholdToCover, 20, SoePayments.CashOrCheck, null, false, (decimal?)99 },
            new object[] { 17605, ExerciseStatus.Settled, SoePayments.StockSwap, 20, SoePayments.CashOrCheck, null, true, null  },
            new object[] { 17606, ExerciseStatus.Settled, SoePayments.CashOrCheck, -20, SoePayments.FromAccount, null, false, null },
            new object[] { 17607, ExerciseStatus.Settled, SoePayments.FromAccount, -20, SoePayments.PayrollWithholding, null, false, null },
            new object[] { 17608, ExerciseStatus.Settled, SoePayments.PayrollWithholding, -20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17609, ExerciseStatus.Settled, SoePayments.Loan, -20, SoePayments.CashOrCheck, null, false, null  },
            new object[] { 17610, ExerciseStatus.Settled, SoePayments.Cashless, -20, null, (decimal?)20, false, null  },
            new object[] { 17611, ExerciseStatus.Settled, SoePayments.SellToCover, -20, SoePayments.CashOrCheck, (decimal?)199, false, null  },
            new object[] { 17612, ExerciseStatus.Settled, SoePayments.WithholdToCover, -20, SoePayments.StockSwap, null, true, (decimal?)1 },
            new object[] { 17613, ExerciseStatus.Settled, SoePayments.StockSwap, -20, SoePayments.StockSwap, null, true, (decimal?)1 },
            /*
            new object[] { 20733, ExerciseStatus.Settled, SoePayments.FromAccount, -20, SoePayments.PayrollWithholding, null, false, null  },
            new object[] { 20734, ExerciseStatus.Settled, SoePayments.CashOrCheck, -20, SoePayments.FromAccount, null, false, null },
            new object[] { 20735, ExerciseStatus.Settled, SoePayments.WithholdToCover, -20, SoePayments.CashOrCheck, null, false, null },
            */
        };

        /// <summary>
        /// Test NQSO Exercising
        /// </summary>
        [Priority(1)]
        [TestCaseSource(nameof(ExerciseNqsoData))]
        public void ExerciseNqso(int TC, ExerciseStatus exerciseStatus, string awardPaymentMethod, int fmvDelta,
            string taxPaymentMethod, decimal? salePrice, bool attestation, decimal? fmvForSharePayment)
        {
            int sharesToExercise = 10;
            decimal fmv = award.GrantPrice + fmvDelta;

            grantDetailsProfile.Load();
            var exercisePage = GrantDetailsActions.NewOptionExercise();
            exercisePage.EnterExerciseDate(DateTime.Today);
            exercisePage.EnterSharesToExercise(sharesToExercise);
            exercisePage.SelectExerciseMode(exerciseStatus);
            if (awardPaymentMethod != null) exercisePage.SelectGrantPricePaymentMethod(awardPaymentMethod);
            exercisePage.EnterFmvForExerciseDate(fmv);
            if (taxPaymentMethod != null) exercisePage.SelectTaxesDuePaymentMethod(taxPaymentMethod);
            if (salePrice != null) exercisePage.EnterSalePrice((decimal)salePrice);
            if (fmvForSharePayment != null) exercisePage.EnterFmvForSharePayment((decimal)fmvForSharePayment);
            if (attestation) exercisePage.AttestationBox.Select();

            Assert.That(exercisePage.FmvForExerciseDateAsDecimal, Is.EqualTo(fmv));

            var details = exercisePage.SaveExercise();

            Assert.Multiple(() =>
            {
                Assert.That(details.ExerciseStatusAsEnum, Is.EqualTo(exerciseStatus));
                if (taxPaymentMethod != null) Assert.That(details.TaxPaymentMethod, Is.EqualTo(taxPaymentMethod));
                Assert.That(details.FmvOnExerciseDateAsDecimal, Is.EqualTo(fmv));
                Assert.That(details.GrantPriceMethod, Is.EqualTo(SoePayments.CashlessConvert(awardPaymentMethod)));
                Assert.That(details.SharesExercisedAsDecimal, Is.EqualTo(sharesToExercise));
                if (salePrice != null) Assert.That(details.SalePriceAsDecimal, Is.EqualTo(salePrice));

                if (fmvForSharePayment != null)
                {
                    var expectedFmvValue = taxPaymentMethod == SoePayments.WithholdToCover ? 0 : fmvForSharePayment;
                    var actualFmvValue = awardPaymentMethod == SoePayments.StockSwap ? details.StockSwapFMVAsDecimal : details.WitholdToCoverFmvAsDecimal;
                    Assert.That(actualFmvValue, Is.EqualTo(expectedFmvValue));
                }
            });
        }

        [Test]
        [Priority(1)]
        public void CheckListOfExercisableOptions_TC31875()
        {
            GrantsList.Load();
            var newExercisePage = GrantsListActions.NewOptionExercise();
            newExercisePage.SetParticipant(equityHolder.EquityHolderCode);

            Assert.That(newExercisePage.Items, Has.Exactly(1).Items);
            var exercisableItem = newExercisePage.Items.Single();
            Assert.That(exercisableItem.GrantNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(exercisableItem.GrantType, Is.EqualTo(award.AwardType.GetDescription()));
            Assert.That(DiabloHelper.ParseDate(exercisableItem.GrantDate), Is.EqualTo(award.GrantDate));
            Assert.That(decimal.Parse(exercisableItem.SharesGranted), Is.EqualTo(award.SharesGranted));
            Assert.That(decimal.Parse(exercisableItem.SharesPrice, NumberStyles.Currency), Is.EqualTo(award.GrantPrice));
            Assert.That(decimal.Parse(exercisableItem.SharesVested), Is.EqualTo(award.SharesVested));
            Assert.That(decimal.Parse(exercisableItem.SharesCancelled), Is.EqualTo(award.CancelledShares));
            Assert.That(decimal.Parse(exercisableItem.SharesExercisable), Is.EqualTo(award.ExercisableShares));
        }

        [Test]
        [Priority(1)]
        public void OrdinaryIncomeRecalculation_TC29284()
        {
            const int sharesToExercise = 50;
            decimal oldFmvFactor = (decimal)StaticRandom.GetDouble(1.5, 3);
            decimal newFmvFactor = (decimal)StaticRandom.GetDouble(1.5, 3);
            decimal oldFmv = Math.Round(award.GrantPrice * oldFmvFactor);
            decimal newFmv = Math.Round(award.GrantPrice * newFmvFactor);
            decimal oldExpectedOrdinaryIncome = (oldFmv - award.GrantPrice) * sharesToExercise;
            decimal newExpectedOrdinaryIncome = (newFmv - award.GrantPrice) * sharesToExercise;

            DashboardPage.Load();
            NewOptionExercisePage.Load();
            NewOptionExercisePage.SetParticipant(equityHolder.EquityHolderCode);
            NewOptionExercisePage.SelectGrant(award.AwardNumber);
            NewOptionExercisePage.EnterExerciseDate(DateTime.Today);
            NewOptionExercisePage.EnterSharesToExercise(sharesToExercise);
            NewOptionExercisePage.SelectExerciseMode(ExerciseStatus.Transacted);
            NewOptionExercisePage.SelectGrantPricePaymentMethod(AwardPaymentMethod.CashCheck);
            NewOptionExercisePage.SelectTaxesDuePaymentMethod(TaxPaymentMethod.CashCheck);
            NewOptionExercisePage.EnterFmvForExerciseDate(oldFmv);
            var transactionDetailsPage = NewOptionExercisePage.SaveExercise();

            int ordinaryIncome = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Ordinary Income").CashValueAsDecimal;
            Assert.That(ordinaryIncome, Is.EqualTo(oldExpectedOrdinaryIncome));

            transactionDetailsPage.EnterFmvOnExerciseDate(newFmv);
            transactionDetailsPage.Actions.RecalculateAndSave();

            ordinaryIncome = (int)transactionDetailsPage.ExerciseSettlementDetailsRecords.Single(r => r.Name == "Ordinary Income").CashValueAsDecimal;
            Assert.That(ordinaryIncome, Is.EqualTo(newExpectedOrdinaryIncome));
        }
    }
}
