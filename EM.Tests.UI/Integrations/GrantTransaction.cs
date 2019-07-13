using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.Model.Diablo.Settings.Plans.Tabs;
using EM.Tests.UI.Model.Diablo.Settings.Securities.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using static EM.Tests.UI.Model.Diablo.Administration.Transactions.NewOptionExercisePage;

namespace EM.Tests.UI.Integrations
{
    public class GrantTransaction : BaseDiabloTest
    {
        int awardId;
        AwardType? awardType;
        EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [SetUp]
        public void SetUp()
        {
            awardId = 0;
            awardType = null;
        }

        [TearDown]
        public void TearDown()
        {
            if (awardId != 0 && awardType != null)
            {
                ApiClient.DeleteAward((AwardType)awardType, awardId).CheckSuccess();
            }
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

            var date = DateTime.Now.AddYears(-2);
            var award = new NQSO()
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = EquityHolder,
                PlanId = TestData.PlanId.OptionPlan,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                SharesGranted = 1000,
                GrantPrice = 10,
            };
            award = FixtureTemporaryEntities.CreateAndGetAward(award, true);

            var page = new GrantDetailsProfile(Driver, output, award.AwardType, award.Id, SecuredPage);

            // Note the number of shares exerciseable
            var exercisableShares = page.Load().ExercisableSharesAsInt;
            Assert.That(exercisableShares, Is.Not.Zero);
            var grantNumber = page.GrantNumber;

            var ex = GrantDetailsActions.NewOptionExercise();
            ex.EnterExerciseDate(DiabloHelper.Today());
            ex.EnterSharesToExercise(sharesToExercise);
            ex.SelectExcersiceMode(ExerciseMode.Transacted);
            ex.SelectGrantPricePaymentMethod(SoePayments.CashOrCheck);
            ex.SelectTaxesDuePaymentMethod(SoePayments.CashOrCheck);
            ex.EnterFmvForExerciseDate(32);
            ex.SaveExercise();

            page.Load();
            Assert.AreEqual(exercisableShares - sharesToExercise, page.ExercisableSharesAsInt);

            // Delete exercise Transaction
            EquityTransactionsList.Load().FilterByGrantNumber(grantNumber).Grid.SelectAll();
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            page.Load();
            Assert.AreEqual(exercisableShares, page.ExercisableSharesAsInt);
        }

        [Test]
        [Priority(1)]
        public void FMVTaxableCompensationIssueForOptionExerciseFMVNQSOSalePrice_TC28544()
        {
            awardType = AwardType.NQSO;
            var date = new DateTime(2017, 10, 25);
            var sharesGranted = 100;
            var grantPrice = 10;
            var salePrice = 160;
            var grantDate = date.AddYears(-1);
            var expectedFmv = sharesGranted * (salePrice - grantPrice);

            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id).AddAllPaymentMethods((AwardType)awardType);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var securityPrices = new SecurityDetailsPrices(Driver, output, security.Id, SecuredPage);
            var planFmv = new PlanDetailsFmv(Driver, output, plan.Id, SecuredPage);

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

            var grant = new GrantManager(Driver, output, SecuredPage)
            {
                EquityHolderCode = EquityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                VestingTemplate = TestData.VestingTemplateName.Cliff,
                GrantDate = DiabloHelper.Date(grantDate),
                SharesGranted = sharesGranted.ToString(),
                GrantPrice = grantPrice.ToString(),
            }.Create((AwardType)awardType);
            var profile = grant.ActivateAndOpen();
            awardId = profile.Id;
            awardType = profile.AwardType;
            var ex = GrantDetailsActions.NewOptionExercise();
            ex.EnterExerciseDate(date);
            ex.EnterSharesToExercise(sharesGranted);
            ex.SelectExcersiceMode(ExerciseMode.Transacted);
            ex.SelectGrantPricePaymentMethod(AwardPaymentMethod.SellToCover);
            ex.SelectTaxesDuePaymentMethod(TaxPaymentMethod.SellToCover);
            ex.EnterSalePrice(salePrice);

            //Assert.AreEqual(149m, ex.FmvForExerciseDateAsDecimal);

            var tr = ex.SaveExercise();
            Assert.AreEqual(expectedFmv, tr.OrdinaryIncomeAsDecimal);
        }
    }
}