using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Transactions
{
    [Category(TestCategory.TdaOnly)]
    class LongSharesActionsTests : BaseTdaDiabloTest
    {
        private Security security;
        private ESPPPlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            LongShares.Load();

            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);
            EquityTransactionsList.Load().Grid.FilterReset();
        }


        [Test]
        [Priority(1)]
        public void DeleteSelectedRsAward_TC46732()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

            // Give an award to the participant
            var award = AwardFactory.CreateRSA(equityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.Cliff, DateTime.Today.AddMonths(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            ApiClient.ProcessRestrictedAwardEvent(TaxEventType.VestWithRelease, award.Id, award.AwardNumber, DateTime.Today).CheckSuccess();

            //Prepare the info for the lot deletion
            var allRsTaxableEventIds = ApiClient.GetRestrictedAwardEventsByAwardId(award.Id).Select(x => x.Id);
            var allLotsByRsTaxableEventIds = Db.AllLotIdsForRsAwardsFromDatabase(allRsTaxableEventIds);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteAllLongShareLots(allLotsByRsTaxableEventIds));

            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, award.AwardNumber);
            var longSharesRecords = LongShares.Grid.SelectAllWhereEquals(LongShares.Column.SourceId, award.AwardNumber);
            Assert.That(longSharesRecords, Is.EqualTo(1));
            LongSharesActions.DeleteSelectedAndConfirm();

            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);
            Assert.That(grantNumbers.Count, Is.EqualTo(0));
        }

      
    }
}
