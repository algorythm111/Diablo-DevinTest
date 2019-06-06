using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Awards.Helpers;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.SharedPages;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.ProcessRsEventsPage;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class VestingScheduleEdit : BaseDiabloTest
    {
        StockIncentivePlan plan;
        PerformanceCycleParameter cycle;
        EquityHolder equityHolder;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            var securityId = TestData.SecurityId.OptionShares;

            plan = PlanFactory.CreateStockIncentivePlan(CompanyId, securityId);
            plan.Id = FixtureTemporaryEntities.CreatePlan(plan);

            cycle = PerformanceCycleFactory.PerformanceCycle(plan.Id, plan.PlanName);
            cycle.Id = FixtureTemporaryEntities.CreatePerformanceCycleParameter(cycle);

            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);
        }

        [Priority(2)]
        [TestCase(26770, 26771, AwardType.CRSU, 1)]
        [TestCase(26776, 26777, AwardType.PSSM, 1)]
        [TestCase(26778, 26779, AwardType.RSA, 1)]
        [TestCase(26780, 26781, AwardType.RSU, 0)]
        [TestCase(26764, 26765, AwardType.NQSO, -1)]
        [TestCase(26772, 26773, AwardType.ISO, -1)]
        [TestCase(26782, 26783, AwardType.PNQ, -1)]
        [TestCase(26768, 26769, AwardType.CPSUM, -1)]
        [TestCase(26766, 26767, AwardType.CPSUB, -1)]
        [TestCase(26774, 26775, AwardType.PSSB, 1)]

        public void VestingScheduleAddDelete(int TC1, int TC2, AwardType awardType, int months)
        {
            var grantDate = DateTime.Today.AddMonths(months);
            var newVestingDate = DateTime.Today.AddMonths(1).AddDays(1);
            var vestingTemplateId = TestData.VestingTemplateId.OneYear;

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, vestingTemplateId, cycle.Id, grantDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var page = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            page.Load();
            var newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(newVestingDate);
            if (awardType.IsBankingModel() && !awardType.IsOptionGrant())
            {
                Assert.That(newVestingScheduleModal.SaveExpectingError().MessageText,
                    Is.EqualTo("Custom Banking Performance Awards cannot be accelerated."));
                Assert.Pass();
            }

            newVestingScheduleModal.Save();
            Assert.That(page.ScheduleDatesAsDateTime, Does.Contain(newVestingDate));

            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            var segment = modifyVestingScheduleModal.Segments[0];
            var newDate = segment.VestDateAsDateTime.AddDays(1);
            segment.EnterVestDate(newDate);
            modifyVestingScheduleModal.Save();
            var alert = new Alert(Driver).ExpectingSuccess().Load();
            Assert.That(alert.MessageText, Does.Contain("Saved"));
            Assert.That(page.ScheduleDatesAsDateTime, Does.Contain(newVestingDate));

            VestingScheduleMaintenanceActions.DeleteAndConfirm();
            Assert.That(page.ScheduleDatesAsDateTime, Does.Not.Contain(newVestingDate));
        }

        [Priority(2)]
        [TestCase(26800, AwardType.NQSO)]
        [TestCase(26802, AwardType.CPSUB)]
        [TestCase(26803, AwardType.CPSUM)]
        [TestCase(26803, AwardType.CRSU)]
        [TestCase(26804, AwardType.ISO)]
        [TestCase(26805, AwardType.PSSB)]
        [TestCase(26806, AwardType.PSUM)]
        [TestCase(26807, AwardType.RSA)]
        [TestCase(26808, AwardType.RSU)]
        [TestCase(26809, AwardType.PNQ)]
        public void VestingScheduleModify(int TC, AwardType awardType)
        {
            var awardDate = DateTime.Today.AddYears(1);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var page = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            page.Load();
            var modal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();

            if (new[] { AwardType.PSSB, AwardType.CPSUB }.Contains(awardType))
            {
                Assert.True(modal.IsIsoNonCompliance, "IsIsoNonCompliance");
                Assert.That(modal.IsoNonComplianceMessage, Is.EqualTo("MODIFICATION OF THE VESTING SCHEDULE IS PROHIBITED."));
                return;
            }

            var shares = (int)modal.SharesAsDecimal;
            var shares0 = shares / 3;
            var shares1 = shares / 3;
            var vestingStartDate = modal.VestingStartDateAsDateTime;
            var vestDate0 = vestingStartDate.AddMonths(1);
            var vestDate1 = vestingStartDate.AddMonths(2);
            var vestDate2 = vestingStartDate.AddMonths(3);

            modal.AddRows(2);
            modal.Segments[0].EnterShares(shares0);
            modal.Segments[0].EnterVestDate(vestDate0);
            modal.Segments[1].EnterShares(shares1);
            modal.Segments[1].EnterVestDate(vestDate1);
            modal.Segments[2].EnterVestDate(vestDate2);
            var p = modal.Save();

            var vestingSegments = p.GetSegments();
            Assert.That(vestingSegments.Count, Is.EqualTo(3));
            Assert.That(vestingSegments[0].SharesAsDecimal, Is.EqualTo(shares0));
            Assert.That(vestingSegments[1].SharesAsDecimal, Is.EqualTo(shares1));
            Assert.That(vestingSegments[0].Date, Is.EqualTo(vestDate0));
            Assert.That(vestingSegments[1].Date, Is.EqualTo(vestDate1));
            Assert.That(vestingSegments[2].Date, Is.EqualTo(vestDate2));
        }

        [Priority(1)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        public void VestingScheduleModifyNamedCustom_TC31857(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddYears(1);

            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, null, null, awardDate);
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var page = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);

            page.Load();
            var modal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();

            var shares = modal.SharesAsDecimal;
            var shares0 = shares / 2;
            var vestingStartDate = modal.VestingStartDateAsDateTime;
            var vestDate0 = vestingStartDate.AddMonths(1);
            var vestDate1 = vestingStartDate.AddMonths(2);

            modal.AddRows(1);
            modal.Segments[0].EnterShares(shares0);
            modal.Segments[0].EnterVestDate(vestDate0);
            modal.Segments[1].EnterVestDate(vestDate1);
            modal.Save();
            var profile = GrantDetailsTabBar.OpenProfile();

            Assume.That(profile.VestingTemplate, Is.EqualTo("-- Custom --"),
                "Bug 32015:UX - Vesting schedule name not updating to show 'custom' sometimes");
        }

        [Priority(2)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.PSUM)]
        public void ModifyingVestingScheduleWithDeferralChangesVestedShares_TC20962(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddYears(-3);
            var numSharesGranted = 100;

            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.TwoYear50, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.ReleaseDateAfterDeferral = DateTime.Today.AddYears(1);
            ApiClient.UpdateAward(award);

            var awardProfilePage = new GrantDetailsProfile(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            Assert.That(awardProfilePage.OutstandingSharesAsDecimal, Is.EqualTo(0), "OutstandingShares");
            Assert.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(numSharesGranted), "VestedBalance");

            new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments.Last().EnterVestDate(DateTime.Today.AddYears(2));
            modifyVestingScheduleModal.Save();

            awardProfilePage = new GrantDetailsProfile(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage).Load();
            Assert.That(awardProfilePage.OutstandingSharesAsDecimal, Is.EqualTo(numSharesGranted / 2), "OutstandingShares");
            Assert.That(awardProfilePage.VestedBalanceAsDecimal, Is.EqualTo(numSharesGranted / 2), "VestedBalance");
        }

        [Priority(2)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.CRSU)]
        public void ModifyingVestingScheduleAfterRelease_TC15792(AwardType awardType)
        {
            var awardDate = DateTime.Today.AddYears(-3);
            var numSharesGranted = 100;

            var newVestDate3 = awardDate.AddYears(3).AddMonths(1);
            var newVestDate4 = awardDate.AddYears(4).AddMonths(1);
            var newShares3 = 35;
            var newShares4 = numSharesGranted / 2 - newShares3;

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Process 2 of 4 tranches
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(awardType.IsCashSettled() ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(awardDate, awardDate.AddMonths(30));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(2));
            ProcessRsEventsPage.ProcessAllRecords();

            // Open the vesting schedule modification dialog and make sure the 2 processed tranches are read-only
            var awardVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            Assert.That(modifyVestingScheduleModal.Segments.Select(s => s.DateEnabled), Is.EqualTo(new[] { false, false, true, true }));
            Assert.That(modifyVestingScheduleModal.Segments.Select(s => s.SharesEnabled), Is.EqualTo(new[] { false, false, true, false }));

            // Modify the editable fields and save
            modifyVestingScheduleModal.Segments[2].EnterShares(newShares3);
            modifyVestingScheduleModal.Segments[2].EnterVestDate(newVestDate3);
            modifyVestingScheduleModal.Segments[3].EnterVestDate(newVestDate4);
            modifyVestingScheduleModal.Save();

            // Verify that the vesting schedule has been changed
            awardVestingSchedulePage.Load();
            var vestingSegments = awardVestingSchedulePage.GetSegments();
            Assert.That(vestingSegments.Count, Is.EqualTo(4));
            Assert.That(vestingSegments[2].SharesAsDecimal, Is.EqualTo(newShares3));
            Assert.That(vestingSegments[3].SharesAsDecimal, Is.EqualTo(newShares4));
            Assert.That(vestingSegments[2].Date, Is.EqualTo(newVestDate3));
            Assert.That(vestingSegments[3].Date, Is.EqualTo(newVestDate4));
        }

        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [Priority(2)]
        public void VestingScheduleGaapModificationBox_TC22524(AwardType awardType)
        {
            var award = AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, DateTime.Today.AddYears(-1));
            award.AwardNumber = GetNextName();
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            var awardVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(award.GrantDate.AddMonths(1));
            newVestingScheduleModal.Save();

            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.GaapModification.Select();
            modifyVestingScheduleModal.Save();

            awardVestingSchedulePage.Reload();
            awardVestingSchedulePage.ClickScheduleDate(awardVestingSchedulePage.ScheduleDates.Count - 1);
            modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            Assert.That(modifyVestingScheduleModal.GaapModification.Selected);
            modifyVestingScheduleModal.Exit();
        }

        [Priority(2)]
        [TestCase(AwardType.RSU)]
        public void DeletingAccelerationAfterRelease_TC35108(AwardType awardType)
        {
            var awardDate = new DateTime(2017, 5, 1);
            var accelerationDate1 = new DateTime(2018, 4, 1);
            var accelerationDate2 = new DateTime(2018, 6, 1);

            // Create an award
            var award = (IRestrictedAward)AwardFactory.CreateAward(awardType, equityHolder.Id, plan.Id, TestData.VestingTemplateId.FourYear25, null, awardDate);
            award.AwardNumber = GetNextName();
            award.SharesGranted = 320;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Accelerate the first tranche
            var awardVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            var newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(accelerationDate1);
            newVestingScheduleModal.Save();
            var modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[0].EnterShares(100);
            modifyVestingScheduleModal.Save();

            // Process the first tranche
            ProcessRsEventsPage.Load();
            ProcessRsEventsPage.SelectEventType(awardType.IsCashSettled() ? RsEventTypes.CrsuPayoutWithRelease : RsEventTypes.VestWithRelease);
            ProcessRsEventsPage.EnterGrantNumber(award.AwardNumber);
            ProcessRsEventsPage.SetVestDateRanges(awardDate, awardDate.AddMonths(18));
            ProcessRsEventsPage.ViewRecords();
            Assert.That(ProcessRsEventsPage.Grid.Count, Is.EqualTo(1), "The award is not in the list");
            Assert.That(ProcessRsEventsPage.Grid.IsRowSelectable(0), Is.True, "The award is not processable");
            ProcessRsEventsPage.ProcessAllRecords();

            // Accelerate the second tranche
            awardVestingSchedulePage = new GrantDetailsVestingSchedule(Driver, awardType, award.Id, SecuredPage).Load();
            newVestingScheduleModal = VestingScheduleMaintenanceActions.NewVestingSchedule();
            newVestingScheduleModal.EnterDate(accelerationDate2);
            newVestingScheduleModal.Save();
            modifyVestingScheduleModal = VestingScheduleMaintenanceActions.ModifyVestingSchedule();
            modifyVestingScheduleModal.Segments[1].EnterShares(100);
            modifyVestingScheduleModal.Save();

            // Delete the acceleration
            VestingScheduleMaintenanceActions.DeleteAndConfirm();
        }
    }
}