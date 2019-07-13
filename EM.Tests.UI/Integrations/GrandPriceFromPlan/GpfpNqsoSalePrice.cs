using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.UI.Factory;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Transactions;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;

namespace EM.Tests.UI.Integrations
{
    public class GpfpNqsoSalePrice : BaseDiabloTest
    {
        Security Security;
        EquityHolder EquityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            Security = SecurityFactory.CreateSecurity2(CompanyId);
            Security.Id = FixtureTemporaryEntities.CreateSecurity(Security);

            EquityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            EquityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(EquityHolder);
        }

        [Priority(1)]
        [TestCase(19832, SoePayments.Cashless)]
        [TestCase(19833, SoePayments.SellToCover)]
        public void NQSOSalePrice(int TC, string method)
        {
            var awardType = AwardType.NQSO;
            decimal salePrice = 60;

            //Create plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, Security.Id);
            plan.PlanName = Security.SecurityName;
            var elect = new ExercisePaymentShareElectionConfiguration
            {
                AwardType = awardType
            };
            elect.AllowedGrantPaymentMethods.Add(AwardPaymentMethod.SellToCover);
            elect.AllowedTaxPaymentMethods.Add(TaxPaymentMethod.SellToCover);
            elect.AllowedShareElectionMethods.Add(ShareElectionMethod.SellAll);
            plan.ExercisePaymentShareElections.Add(elect);
            var planId = FixtureTemporaryEntities.CreatePlan(plan);

            //Create award
            var date = DateTime.Now.AddDays(-2);
            var grant = new NQSO
            {
                GrantDate = date,
                VestingStartDate = date,
                AccountingCreateDate = date,
                EquityHolder = EquityHolder,
                PlanId = planId,
                SharesGranted = 100,
                GrantPrice = 20,
                VestingTemplateId = TestData.VestingTemplateId.Cliff,
                AwardNumber = GetNextName(),
                OptionExpirationDate = DateTime.Now.AddYears(1),
            };
            grant = FixtureTemporaryEntities.CreateAndGetAward(grant, true);

            var detailsPage = new GrantDetailsProfile(Driver, output, awardType, grant.Id, SecuredPage).Load();
            var newExercise = GrantDetailsActions.NewOptionExercise();
            Assert.AreEqual(grant.SharesGranted, newExercise.GrantFromStorage.SharesExercisableAsDecimal);
            newExercise
                .EnterExerciseDate(DiabloHelper.Today())
                .EnterSharesToExercise(grant.SharesGranted.ToString())
                .SelectExcersiceMode(NewOptionExercisePage.ExerciseMode.Transacted)
                .SelectGrantPricePaymentMethod(method)
                .EnterSalePrice(salePrice);
            if (method == SoePayments.SellToCover)
                newExercise.SelectTaxesDuePaymentMethod(method);

            var transactionDetails = newExercise.SaveExercise();
            Assert.AreEqual(salePrice, transactionDetails.SalePriceAsDecimal);
        }
    }
}
