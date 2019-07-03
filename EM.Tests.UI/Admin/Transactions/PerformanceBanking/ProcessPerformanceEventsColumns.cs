using EM.BusinessLogic.Transactions.Enums;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.TestBase;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.Awards.Enums;

namespace EM.Tests.UI.Admin.Transactions.PerformanceBanking
{
    public class ProcessPerformanceEventsColumns : BaseDiabloTest
    {
        [Test]
        [Priority(2)]
        public void PerformanceBankingDefaultColumns_TC42783()
        {
            var award = AwardFactory.CreatePSSB(FixtureEntityBin.EquityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceBanking);
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ClickViewRecords();

            using (var cusomizeColumnsDialog = ParticipantsList.Grid.CustomizeColumns())
            {
                Assert.That(cusomizeColumnsDialog.VisibleSelectedColumns, Is.EquivalentTo(new[] {
                    ProcessPerformanceEvents.Column.Name,
                    ProcessPerformanceEvents.Column.ParticipantId,
                    ProcessPerformanceEvents.Column.GrantDate,
                    ProcessPerformanceEvents.Column.GrantNumber,
                    ProcessPerformanceEvents.Column.GrantType,
                    ProcessPerformanceEvents.Column.MetricName,
                    ProcessPerformanceEvents.Column.BeginDate,
                    ProcessPerformanceEvents.Column.EndDate,
                    ProcessPerformanceEvents.Column.EventTargetShares,
                    ProcessPerformanceEvents.Column.SharesToCancel,
                    ProcessPerformanceEvents.Column.IncrementalShares,
                    ProcessPerformanceEvents.Column.ActualPerformanceFactor,
                    ProcessPerformanceEvents.Column.FactoredShares
                }));
            }
        }

        [Test]
        [Priority(2)]
        public void PerformanceNQVestingDefaultColumns_TC42783()
        {
            var award = AwardFactory.CreatePNQ(FixtureEntityBin.EquityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.PerformanceNqVesting);
            ProcessPerformanceEvents.ClickViewRecords();

            using (var cusomizeColumnsDialog = ParticipantsList.Grid.CustomizeColumns())
            {
                Assert.That(cusomizeColumnsDialog.VisibleSelectedColumns, Is.EquivalentTo(new[] {
                    ProcessPerformanceEvents.Column.Name,
                    ProcessPerformanceEvents.Column.ParticipantId,
                    ProcessPerformanceEvents.Column.GrantDate,
                    ProcessPerformanceEvents.Column.GrantNumber,
                    ProcessPerformanceEvents.Column.VestDate,
                    ProcessPerformanceEvents.Column.TargetSharesGranted,
                    ProcessPerformanceEvents.Column.IncrementalShares,
                    ProcessPerformanceEvents.Column.CancelledShares
                }));
            }
        }

        [Test]
        [Priority(2)]
        public void PerformanceVestWithReleaseMultiplierDefaultColumns_TC42783()
        {
            var award = AwardFactory.CreatePSUM(FixtureEntityBin.EquityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Multiplier);
            ProcessPerformanceEvents.EnterPerformanceFactor(100);
            ProcessPerformanceEvents.ClickViewRecords();

            using (var cusomizeColumnsDialog = ParticipantsList.Grid.CustomizeColumns())
            {
                Assert.That(cusomizeColumnsDialog.VisibleSelectedColumns, Is.EquivalentTo(new[] {
                    ProcessPerformanceEvents.Column.Name,
                    ProcessPerformanceEvents.Column.ParticipantId,
                    ProcessPerformanceEvents.Column.GrantDate,
                    ProcessPerformanceEvents.Column.GrantNumber,
                    ProcessPerformanceEvents.Column.GrantType,
                    ProcessPerformanceEvents.Column.Plan,
                    ProcessPerformanceEvents.Column.Relationship,
                    ProcessPerformanceEvents.Column.ParticipantStatus,
                    ProcessPerformanceEvents.Column.VestingDate,
                    ProcessPerformanceEvents.Column.GrantAcceptanceReleaseDate,
                    ProcessPerformanceEvents.Column.TargetSharesAwarded,
                    ProcessPerformanceEvents.Column.TargetDeusAwarded,
                    ProcessPerformanceEvents.Column.TargetSharesScheduledToVest,
                    ProcessPerformanceEvents.Column.TargetDeusScheduledToVest,
                    ProcessPerformanceEvents.Column.PerformanceFactor,
                    ProcessPerformanceEvents.Column.NoOfDeusToBeEarnedAndVesting,
                    ProcessPerformanceEvents.Column.NoOfDeusToCancel,
                    ProcessPerformanceEvents.Column.NoOfIncrementalDeus,
                    ProcessPerformanceEvents.Column.NoOfIncrementalShares,
                    ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting,
                    ProcessPerformanceEvents.Column.NoOfSharesToCancel,
                    ProcessPerformanceEvents.Column.GrantPackageCode,
                    ProcessPerformanceEvents.Column.Country,
                    ProcessPerformanceEvents.Column.Subsidiary,
                    ProcessPerformanceEvents.Column.Branch,
                    ProcessPerformanceEvents.Column.AwardLabels,
                }));
            }
        }

        [Test]
        [Priority(2)]
        public void PerformanceVestWithReleaseBankingDefaultColumns_TC42783()
        {
            var award = AwardFactory.CreatePSUB(FixtureEntityBin.EquityHolder.Id, TestData.PlanId.OptionPlan, TestData.VestingTemplateId.OneYear, TestData.PerformanceCycleId.OneYearCycle, DateTime.Today.AddYears(-2));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            ApiClient.ProcessPerformanceEvent(award.AwardNumber, PerformanceAwardType.Banking, PerformanceEventType.PerformanceBanking, 100);

            ProcessPerformanceEvents.Load();
            ProcessPerformanceEvents.SelectEventType(PerformanceEventType.VestWithRelease);
            ProcessPerformanceEvents.SelectPerformanceModel(PerformanceAwardType.Banking);
            ProcessPerformanceEvents.ClickViewRecords();

            using (var cusomizeColumnsDialog = ParticipantsList.Grid.CustomizeColumns())
            {
                Assert.That(cusomizeColumnsDialog.VisibleSelectedColumns, Is.EquivalentTo(new[] {
                    ProcessPerformanceEvents.Column.Name,
                    ProcessPerformanceEvents.Column.ParticipantId,
                    ProcessPerformanceEvents.Column.GrantDate,
                    ProcessPerformanceEvents.Column.GrantNumber,
                    ProcessPerformanceEvents.Column.GrantType,
                    ProcessPerformanceEvents.Column.Plan,
                    ProcessPerformanceEvents.Column.Relationship,
                    ProcessPerformanceEvents.Column.ParticipantStatus,
                    ProcessPerformanceEvents.Column.VestingDate,
                    ProcessPerformanceEvents.Column.GrantAcceptanceReleaseDate,
                    ProcessPerformanceEvents.Column.TargetSharesAwarded,
                    ProcessPerformanceEvents.Column.TargetDeusAwarded,
                    ProcessPerformanceEvents.Column.TargetSharesScheduledToVest,
                    ProcessPerformanceEvents.Column.TargetDeusScheduledToVest,
                    ProcessPerformanceEvents.Column.PerformanceFactor,
                    ProcessPerformanceEvents.Column.NoOfDeusToBeEarnedAndVesting,
                    ProcessPerformanceEvents.Column.NoOfDeusToCancel,
                    ProcessPerformanceEvents.Column.NoOfIncrementalDeus,
                    ProcessPerformanceEvents.Column.NoOfIncrementalShares,
                    ProcessPerformanceEvents.Column.NoOfSharesToBeEarnedAndVesting,
                    ProcessPerformanceEvents.Column.NoOfSharesToCancel,
                    ProcessPerformanceEvents.Column.GrantPackageCode,
                    ProcessPerformanceEvents.Column.Country,
                    ProcessPerformanceEvents.Column.Subsidiary,
                    ProcessPerformanceEvents.Column.Branch,
                    ProcessPerformanceEvents.Column.AwardLabels,
                }));
            }
        }
    }
}
