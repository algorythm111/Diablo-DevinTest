using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Equityholders;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using System;
using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.Tests.UI.Model.Components;
using EM.BusinessLogic.Awards.Helpers;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.BusinessLogic.Plans;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;

namespace EM.Tests.UI.Admin.Grants
{
    public class EditGrantFractionalShares : BaseDiabloTest
    {
        private EquityHolder equityHolder;
        private StockIncentivePlan plan;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            var planEntity = Db.Database.BS__EMS_STOCK_OPTION_PLANS.Single(p => p.STOCKOPTIONPLANID == plan.Id);
            planEntity.SHAREPRECISION = 8;
            Db.Database.SaveChanges();

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        public void ModifyingVestingScheduleWithFractionalShares(AwardType awardType)
        {
            var sharesGranted = StaticRandom.GetDecimal(10, 100);
            var awardDate = DateTime.Today.AddYears(-3).AddMonths(-6);
            var newSecondTranche = sharesGranted / 3;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var tranches = vestingSchedulePage.GetSegments().Select(s => s.SharesAsDecimal).ToArray();
            Assert.That(tranches.Sum(), Is.EqualTo(sharesGranted).Within(1e-8));

            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            Assert.That(modifyVestingScheduleModal.SharesAsDecimal, Is.EqualTo(sharesGranted).Within(1e-3));
            Assert.That(modifyVestingScheduleModal.TotalSharesAsDecimal, Is.EqualTo(sharesGranted).Within(1e-3));
            modifyVestingScheduleModal.Segments[1].EnterShares(newSecondTranche);
            modifyVestingScheduleModal.Save();

            var newTranches = vestingSchedulePage.GetSegments().Select(s => s.SharesAsDecimal).ToArray();
            Assert.That(newTranches[1], Is.EqualTo(newSecondTranche).Within(1e-8));
            Assert.That(tranches.Sum(), Is.EqualTo(sharesGranted).Within(1e-8));

            var profilePage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(profilePage.VestedBalanceAsDecimal, Is.EqualTo(newTranches.Take(3).Sum()).Within(0.001));

            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            var listRow = GrantsList.Grid.GetData().AsEnumerable().Single();
            Assert.That(listRow.DecimalField(GrantsList.Column.SharesVested), Is.EqualTo(newTranches.Take(3).Sum()).Within(0.001));
            if (!awardType.IsPerformance())
                Assert.That(listRow.DecimalField(GrantsList.Column.UnvestedBalance), Is.EqualTo(newTranches[3]).Within(0.001));
        }

        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.CPSUM)]
        public void CancellationDueToTerminationWithFractionalShares(AwardType awardType)
        {
            var sharesGranted = StaticRandom.GetDecimal(20, 100);
            var awardDate = DateTime.Today.AddYears(-3).AddMonths(-6);

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award);
            award.SetTerminationOverride(TerminationType.Involuntary, TerminationAction.Forfeit, TerminationExercisePeriod.Days, 0);
            ApiClient.UpdateAward(award);

            var vestingSchedulePage = new GrantDetailsVestingSchedule(Driver, award.AwardType, award.Id, SecuredPage).Load();
            var tranches = vestingSchedulePage.GetSegments().Select(s => s.SharesAsDecimal).ToArray();
            Assert.That(tranches.Sum(), Is.EqualTo(sharesGranted).Within(1e-8));

            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantDetailsPage.Reload().Terminate(DateTime.Today.AddDays(-10), TermReason.Involuntary);

            var profilePage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(profilePage.CancelledSharesAsDecimal, Is.EqualTo(tranches.Last()).Within(0.001));

            var cancellationsPage = new GrantDetailsCancellations(Driver, award.AwardType, award.Id, SecuredPage).Load();
            Assert.That(cancellationsPage.CancelledAsDecimal, Is.EqualTo(tranches.Last()).Within(0.001));
            Assert.That(cancellationsPage.Items.Single().SharesCancelled, Is.EqualTo(tranches.Last()).Within(0.001));

            GrantsList.Load();
            GrantsList.Grid.CustomizeColumns().MakeColumnsSelected(GrantsList.Column.CancelledShares).Ok();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(decimal.Parse(GrantsList.Grid.GetColumn(GrantsList.Column.OptionsSharesCancelled).Single()), Is.EqualTo(tranches.Last()).Within(0.001));
            GrantsList.Grid.ScrollToColumn(GrantsList.Column.CancelledShares);
            Assert.That(decimal.Parse(GrantsList.Grid.GetColumn(GrantsList.Column.CancelledShares).Single()), Is.EqualTo(tranches.Last()).Within(0.001));
        }

        [TestCase(AwardType.SSAR)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.RSU)]
        public void ModifyingFractionalSharesGranted(AwardType awardType)
        {
            var oldSharesGranted = StaticRandom.GetDecimal(10, 100);
            var newSharesGranted = StaticRandom.GetDecimal(10, 100);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id);
            award.AwardNumber = GetNextName();
            award.SetSharesGranted(oldSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award);

            var profilePage = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage).Load();
            profilePage.EnterSharesGranted(newSharesGranted);
            profilePage.Actions.Save();

            profilePage.Reload();
            if (awardType.IsOptionGrant())
            {
                Assume.That(profilePage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted).Within(1e-8), "Fractional Shares");
                Assert.That(profilePage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted).Within(1e-8));
            }
            else
            {
                Assume.That(profilePage.SharesGrantedAndOriginalSharesGrantedAsDecimals.First(), Is.EqualTo(newSharesGranted).Within(1e-8), "Fractional Shares");
                Assert.That(profilePage.SharesGrantedAndOriginalSharesGrantedAsDecimals.First(), Is.EqualTo(newSharesGranted).Within(1e-8));
                Assert.That(profilePage.SharesGrantedAndOriginalSharesGrantedAsDecimals.ElementAt(1), Is.EqualTo(oldSharesGranted).Within(1e-8));
            }

            var overridesPage = profilePage.TabBar.OpenOverrides();
            Assert.That(overridesPage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted).Within(1e-8));

            GrantsList.Load();
            GrantsList.FilterReset();
            GrantsList.FilterByGrantNumber(award.AwardNumber);
            Assert.That(GrantsList.Grid.GetColumnOfDecimals(GrantsList.Column.SharesGranted).Single(), Is.EqualTo(newSharesGranted).Within(1e-8));
        }
    }
}
