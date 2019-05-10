using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class CreateGrantProcessEvent : BaseDiabloTest
    {
        static readonly DateTime date = DateTime.Today.AddMonths(-1);

        EquityHolder equityHolder;
        StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var security = SecurityFactory.CreateSecurity(CompanyId);
            security.MarketPrices = SecurityFactory.CreateRandomMarketPrices(DateTime.Today.AddYears(-1), DateTime.Today.AddYears(1));
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, security.Id);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(21043, AwardType.RSU)]
        [TestCase(21044, AwardType.RSA)]
        public void CreateReleaseDeleteRelease(int TC, AwardType awardType)
        {
            var grantDate = date;
            var vestingTemplate = TestData.VestingTemplateName.Cliff;

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                GrantDate = DiabloHelper.Date(grantDate),
                VestingTemplate = vestingTemplate,
                Plan = plan.PlanName,
            }.Create(awardType);
            var profile = grant.ActivateAndOpen();
            Assert.That(profile.VestedReleasedAsDecimal, Is.EqualTo(0));
            var grantNumber = GetNextName();
            profile.EnterGrantNumber(grantNumber);
            GrantDetailsActions.Save();
            GrantDetailsActions.NewRsEvent().Process(grantNumber, RsEventTypes.VestWithRelease);
            profile = grant.Open();
            Assert.That(profile.VestedReleasedAsDecimal, Is.EqualTo(profile.VestedBalanceAsDecimal));
            var grid = EquityTransactionsList.Load().Grid;
            grid.FilterReset(EquityTransactionsList.Column.GrantNumber, grantNumber);
            grid.SelectAllWhereEquals(EquityTransactionsList.Column.GrantNumber, grantNumber);
            EquityTransactionsActions.DeleteSelectedAndConfirm();
            profile = grant.Open();
            Assert.That(profile.VestedReleasedAsDecimal, Is.EqualTo(0));
        }

        [Priority(2)]
        [TestCase(21045, AwardType.ISO)]
        [TestCase(21046, AwardType.NQSO)]
        public void CreateExerciseDeleteExercise(int TC, AwardType awardType)
        {
            var grantDate = date;
            var vestingTemplate = TestData.VestingTemplateName.Cliff;

            var grant = new GrantManager(Driver, SecuredPage)
            {
                EquityHolderCode = equityHolder.EquityHolderCode,
                Plan = plan.PlanName,
                GrantDate = DiabloHelper.Date(grantDate),
                VestingTemplate = vestingTemplate,
            }.Create(awardType);
            var profile = grant.ActivateAndOpen();
            Assert.That(profile.VestedExercisedAsDecimal, Is.EqualTo(0));
            var exercisable = profile.ExercisableSharesAsDecimal;
            var grantNumber = GetNextName();
            profile.EnterGrantNumber(grantNumber);
            GrantDetailsActions.Save();

            var page = GrantDetailsActions.NewOptionExercise();
            page.SaveExercise(DateTime.Today, exercisable, ExerciseStatus.Settled, AwardPaymentMethod.CashCheck, TaxPaymentMethod.CashCheck);
            profile = grant.Open();
            Assert.That(profile.VestedExercisedAsDecimal, Is.EqualTo(exercisable));

            var grid = EquityTransactionsList.Load().Grid;
            grid.FilterReset(EquityTransactionsList.Column.GrantNumber, grantNumber);
            grid.SelectAllWhereEquals(EquityTransactionsList.Column.GrantNumber, grantNumber);
            EquityTransactionsActions.DeleteSelectedAndConfirm();

            profile = grant.Open();
            Assert.That(profile.VestedExercisedAsDecimal, Is.EqualTo(0));
        }
    }
}
