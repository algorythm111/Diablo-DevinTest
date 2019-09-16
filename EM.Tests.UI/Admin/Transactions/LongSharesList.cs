using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Transactions.Enums;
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

    class LongSharesList : BaseTdaDiabloTest
    {
        
        [Test]
        [Priority(2)]
        public void OptionExerciseSettledInLongSharesList_TC46390()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);
            
            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(()=>Db.DeleteLongSharesLotRecord(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, grant.AwardNumber);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(1));
            Assert.That(grantNumbers, Is.All.Contain(grant.AwardNumber).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void OptionExerciseModeledInLongSharesList_TC46390()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Modeled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();
            
            //No lots are being created, when an exercise is in Transacted status

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, grant.AwardNumber);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void OptionExerciseTransactedInLongSharesList_TC46390()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Transacted;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            //No lots are being created, when an exercise is in Transacted status

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, grant.AwardNumber);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(0));
        }

    }
}
