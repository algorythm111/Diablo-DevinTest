using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class NqsoSalePrice : BaseDiabloTest
    {
        private Security security;
        private EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity2(CompanyId);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(1)]
        [TestCase(19832, SoePayments.Cashless)]
        [TestCase(19833, SoePayments.SellToCover)]
        public void NQSOSalePrice(int TC, string method)
        {
            decimal salePrice = 60;

            // Create plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.PlanName = GetNextName();
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = AwardType.NQSO
            };
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellAll);
            plan.ExercisePaymentShareElections.Add(elect);
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create award
            var date = DateTime.Now.AddDays(-2);
            var award = AwardFactory.CreateNQSO(equityHolder.Id, plan.Id, TestData.VestingTemplateId.Cliff, date);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 100;
            award.GrantPrice = 20;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();

            var newExercise = GrantDetailsActions.NewOptionExercise();
            Assert.That(newExercise.GrantFromStorage.SharesExercisableAsDecimal, Is.EqualTo(award.SharesGranted));
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(award.SharesGranted.ToString())
                .SelectExerciseMode(ExerciseStatus.Transacted)
                .SelectGrantPricePaymentMethod(method)
                .EnterSalePrice(salePrice);
            if (method == SoePayments.SellToCover)
                newExercise.SelectTaxesDuePaymentMethod(method);

            var transactionDetails = newExercise.SaveExercise();
            Assert.That(transactionDetails.SalePriceAsDecimal, Is.EqualTo(salePrice));
        }
    }
}
