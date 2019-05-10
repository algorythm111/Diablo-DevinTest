using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class GrantTransaction : BaseDiabloTest
    {
        private EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        /// <summary>
        /// NQSO With Shares Exerciseable changes up and down based on transactions
        /// 
        /// Open existing NQSO with Shares exerciseable	
        /// Note the number of shares exerciseable
        /// Complete Exercise
        /// Note Shares Exerciseable 
        ///  - Should have gone down
        /// Delete exercise Transaction
        /// Profile Tab in NQSO shares Exercisable increased
        ///  - Shares should have gone back up to number in step 2.
        /// </summary>
        [Test]
        [Priority(1)]
        public void NqsoSharesExercisableChangesWithTransactions_TC20964()
        {
            const int sharesToExercise = 10;

            var award = AwardFactory.CreateNQSO(EquityHolder.Id, awardDate: DateTime.Today.AddYears(-2));
            award.SharesGranted = 1000;
            award.GrantPrice = 10;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            // Note the number of shares exerciseable
            var exercisableShares = grantDetailsProfile.Load().ExercisableSharesAsDecimal;
            Assert.That(exercisableShares, Is.Not.Zero);
            var grantNumber = grantDetailsProfile.GrantNumber;

            var ex = GrantDetailsActions.NewOptionExercise();
            ex.EnterExerciseDate(DiabloHelper.Today());
            ex.EnterSharesToExercise(sharesToExercise);
            ex.SelectExerciseMode(ExerciseStatus.Transacted);
            ex.SelectGrantPricePaymentMethod(SoePayments.CashOrCheck);
            ex.SelectTaxesDuePaymentMethod(SoePayments.CashOrCheck);
            ex.EnterFmvForExerciseDate(32);
            ex.SaveExercise();

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(exercisableShares - sharesToExercise));

            // Delete exercise Transaction
            EquityTransactionsList.Load().FilterByGrantNumber(grantNumber).Grid.SelectAll();
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            grantDetailsProfile.Load();
            Assert.That(grantDetailsProfile.ExercisableSharesAsDecimal, Is.EqualTo(exercisableShares));
        }

        [Test]
        [Priority(1)]
        public void FMVTaxableCompensationIssueForOptionExerciseFMVNQSOSalePrice_TC28544()
        {
            var awardType = AwardType.NQSO;
            var date = new DateTime(2017, 10, 25);
            var sharesGranted = 100;
            var grantPrice = 10;
            var salePrice = 160;
            var grantDate = date.AddYears(-1);
            var expectedFmv = sharesGranted * (salePrice - grantPrice);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id).AddAllPaymentMethods(awardType);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            var securityPrices = new SecurityDetailPrices(Driver, security.Id, SecuredPage);
            var planFmv = new PlanDetailsFmv(Driver, plan.Id, SecuredPage);

            // Change FMV settings
            planFmv.Load();
            foreach (var option in planFmv.Items)
            {
                if (option.FairMarketValueCategory == FairMarketValueCategory.Options && option.Label == "Taxable Compensation")
                {
                    option.SelectBasis(FMVBasis.Close).SelectPriceDay(PriceDay.TransactionDay).SelectExchangeClosedRule(ExchangeClosedRule.FirstBusinessDayPrior);
                }
                else
                {
                    option.SelectBasis(FMVBasis.Special).SelectPriceDay(PriceDay.PriorDay).SelectExchangeClosedRule(ExchangeClosedRule.FirstBusinessDayPrior);
                }
            }

            planFmv.SellAll.Select();
            planFmv.SellToCover.Select();
            PlanDetailsActions.Save();

            // Add price
            securityPrices.Load();
            securityPrices.Add(date, 150m, 147.25m, 149m, 159m);
            SecurityDetailsActions.Save();

            var grantManager = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(grantDate),
                SharesGranted = sharesGranted.ToString(),
                GrantPrice = grantPrice.ToString(),
            };
            grantManager.Create(awardType);
            var profile = grantManager.ActivateAndOpen();
            var awardId = profile.Id;
            TestTemporaryEntities.QueueDisposal(c => c.DeleteAward(awardType, awardId).CheckSuccess());

            var newExercise = GrantDetailsActions.NewOptionExercise();
            newExercise.EnterExerciseDate(date);
            newExercise.EnterSharesToExercise(sharesGranted);
            newExercise.SelectExerciseMode(ExerciseStatus.Transacted);
            newExercise.SelectGrantPricePaymentMethod(AwardPaymentMethod.SellToCover);
            newExercise.SelectTaxesDuePaymentMethod(TaxPaymentMethod.SellToCover);
            newExercise.EnterSalePrice(salePrice);

            //Assert.AreEqual(149m, ex.FmvForExerciseDateAsDecimal);

            var transactionDetails = newExercise.SaveExercise();
            Assert.That(transactionDetails.OrdinaryIncomeAsDecimal, Is.EqualTo(expectedFmv));
        }
    }
}