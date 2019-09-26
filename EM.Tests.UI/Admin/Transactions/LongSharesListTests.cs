using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.ESPP;
using EM.BusinessLogic.Securities;
using EM.BusinessLogic.Securities.Enums;
using EM.BusinessLogic.Taxes.Enums;
using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Db;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using EM.Tests.UI.Model.Diablo.Administration.OfferingPeriods;
using EM.Tests.UI.Model.Diablo.Administration.Transactions.Tabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;

namespace EM.Tests.UI.Admin.Transactions
{
    [Category(TestCategory.TdaOnly)]
    class LongSharesListTests : BaseTdaDiabloTest
    {
        private Security security;
        private ESPPPlan plan;

        [SetUp]
        public void SetUp()
        {
            Db.AddFeatureRecord(CompanyId, TestData.Feature.LongShares);
        }

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            security = SecurityFactory.CreateSecurity(CompanyId, SecurityType.CommonStock);
            security.Id = FixtureTemporaryEntities.CreateSecurity(security);

            plan = EsppFactory.CreateEsppPlan(security.Id);
            plan.Id = EsppFixtureTemporaryEntities.CreateEsppPlan(plan);

            EquityTransactionsList.Load().Grid.FilterReset();
        }

        [Test]
        [Priority(2)]
        public void OptionExerciseSettledInLongSharesList_TC46390()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, grant.AwardNumber);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(1));
            Assert.That(grantNumbers, Is.All.EqualTo(grant.AwardNumber).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void OptionExerciseModeledInLongSharesList_TC46390()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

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

            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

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

        [Test]
        [Priority(2)]
        public void RsAwardInLongSharesList_TC46391()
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

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, award.AwardNumber);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(1));
            Assert.That(grantNumbers, Is.All.EqualTo(award.AwardNumber).IgnoreCase);
        }

        [Test]
        [Priority(2)]
        public void EsppPurchaseInLongSharesList_TC46392()
        {
            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

            var offeringPeriod = EsppFactory.CreateOfferingPeriod(plan, GetNextName());
            offeringPeriod.Id = EsppTestTemporaryEntities.CreateOfferingPeriod(offeringPeriod);

            var enrollmentPeriod = EsppFactory.CreateEnrollmentPeriod(offeringPeriod, GetNextName());
            enrollmentPeriod.Id = EsppTestTemporaryEntities.CreateEnrollmentPeriod(offeringPeriod.Id, enrollmentPeriod);

            EsppTestTemporaryEntities.CreateUpcomingOfferingPeriodWithEnrollmentPeriod(plan, offeringPeriod);

            var enrollment = EsppFactory.CreateEnrollment(offeringPeriod, enrollmentPeriod.Id, equityHolder);
            enrollment.Id = EsppTestTemporaryEntities.CreateEnrollment(offeringPeriod.Id, enrollment);

            var purchasePeriod = EsppApiClient.GetPurchasePeriodsByOfferingPeriod(offeringPeriod.Id).Single();

            var contribution = EsppFactory.CreateContribution(purchasePeriod.Id, equityHolder, purchasePeriod.BeginDate.Value.AddDays(1));
            contribution.Id = EsppTestTemporaryEntities.CreateContribution(offeringPeriod.Id, purchasePeriod.Id, contribution);

            var purchase = EsppTestTemporaryEntities.CreatePurchase(plan.Id, offeringPeriod.Id, purchasePeriod.Id, purchasePeriod.EndDate.Value, 10, false).Single();
            
            //Prepare the info for the lot deletion
            var lotId = Db.LotIdForEsppPurchaseFromDatabase(purchase.Id);
            EsppTestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));


            //Find the "SourceId" field value
            var sourceId = "OP" + offeringPeriod.OfferingPeriodNumber + "PP" + purchasePeriod.PurchasePeriodNum.ToString();

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, sourceId);
            var grantNumbers = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(grantNumbers.Count, Is.EqualTo(1));
            Assert.That(grantNumbers, Is.All.EqualTo(sourceId));
        }

        [Test]
        [Priority(2)]
        public void LongSharesListFilterByName_TC46693()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            //Prepare a new equity holder
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);
            //Add an account number to te participant
            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.Name, equityHolder.DisplayName);
            var displayName = longShares.Grid.GetColumn(LongShares.Column.Name);

            Assert.That(displayName.Count, Is.EqualTo(1));
            Assert.That(displayName, Is.All.Contain(equityHolder.DisplayName.Trim()));
        }

        [Test]
        [Priority(2)]
        public void LongSharesListFilterByParticipantId_TC46694()
        {
            var awardDate = DateTime.Today.AddMonths(-5);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.ParticipantId, equityHolder.EquityHolderCode);
            var participantId = longShares.Grid.GetColumn(LongShares.Column.ParticipantId);

            Assert.That(participantId.Count, Is.EqualTo(1));
            Assert.That(participantId, Is.All.Contain(equityHolder.EquityHolderCode.Trim()));
        }

        [Test]
        [Priority(2)]
        public void LongSharesListFilterByStatus_TC46695()
        {
            var awardDate = DateTime.Today.AddMonths(-5);


            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.Status, "Created");

            var participantId = longShares.Grid.GetColumn(LongShares.Column.ParticipantId);
            var status = longShares.Grid.GetColumn(LongShares.Column.Status);

            Assert.That(status.Count, Is.GreaterThan(0));
            Assert.That(status, Is.All.Contain("Created"));
        }

        [Test]
        [Priority(2)]
        public void LongSharesListFilterBySourceId_TC46696()
        {
            var awardDate = DateTime.Today.AddMonths(-5);


            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SourceId, grant.GrantNumberWithPrefixAndSuffix);
            var participantId = longShares.Grid.GetColumn(LongShares.Column.ParticipantId);
            var sourceId = longShares.Grid.GetColumn(LongShares.Column.SourceId);

            Assert.That(participantId.Count, Is.EqualTo(1));
            Assert.That(sourceId, Is.All.Contain(grant.GrantNumberWithPrefixAndSuffix.Trim()));
        }

        [Test]
        [Priority(2)]
        public void LongSharesListFilterBySharesHeld_TC46697()
        {
            var awardDate = DateTime.Today.AddMonths(-5);


            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId, GetNextName());
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            AddTdaAccountNumber(equityHolder.Id);

            var grant = (IStockOption)AwardFactory.CreateAward(AwardType.NQSO, equityHolder.Id, FixtureEntityBin.Plan.Id, FixtureEntityBin.VestingTemplateOneMonth.Id, null, awardDate);
            grant.AwardNumber = GetNextName();
            grant = TestTemporaryEntities.CreateAndGetAward(grant, true);

            var exerciseSubmission = TransactionFactory.CreateExerciseSubmission(grant);
            exerciseSubmission.ExerciseStatus = ExerciseStatus.Settled;
            exerciseSubmission.Id = ApiClient.SubmitNewExercise(exerciseSubmission).CheckSuccess().CreatedIds.Single();
            var sharesExercised = exerciseSubmission.SharesToExercise.ToString("0.00").Replace(".00", String.Empty);

            var lotId = Db.LotIdForOptionsFromDatabase(exerciseSubmission.Id);
            TestTemporaryEntities.QueueDisposal(() => ApiClient.DeleteLongSharesLot(lotId));

            EquityTransactionsList.Load();
            var longShares = LongShares.Reload();
            longShares.Grid.FilterReset(LongShares.Column.SharesHeld, sharesExercised);

            var sharesHeld = longShares.Grid.GetColumn(LongShares.Column.SharesHeld);

            Assert.That(sharesHeld.Count, Is.GreaterThan(0));
            Assert.That(sharesHeld, Is.All.EqualTo(sharesExercised));
        }

    }
}
