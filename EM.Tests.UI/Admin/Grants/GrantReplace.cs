using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Awards.Enums;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Flows;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using OpenQA.Selenium;
using System;
using System.Collections.Generic;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Extensions;
using EM.Tests.Core.Factory;
using EM.Tests.Core.WebApi;
using static EM.Tests.UI.Model.Diablo.Administration.Grants.GrantsList;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    [Category(TestCategory.TakesLongTime)]
    public class GrantReplace : BaseDiabloTest
    {
        [Priority(1)]
        [TestCase(AwardType.CPSUB)]
        [TestCase(AwardType.CPSUM)]
        [TestCase(AwardType.CRSU)]
        [TestCase(AwardType.CSAR)]
        [TestCase(AwardType.ISO)]
        [TestCase(AwardType.NQSO)]
        [TestCase(AwardType.PNQ)]
        [TestCase(AwardType.PSSB)]
        [TestCase(AwardType.PSSM)]
        [TestCase(AwardType.PSUB)]
        [TestCase(AwardType.PSUM)]
        [TestCase(AwardType.RSA)]
        [TestCase(AwardType.RSP)]
        [TestCase(AwardType.RSU)]
        [TestCase(AwardType.SSAR)]
        public void CanOpenCancelReplaceModal_TC31855(AwardType awardType)
        {
            var equityHolder = FixtureEntityBin.EquityHolder.BusinessObject;

            var award = TestTemporaryEntities.CreateAndGetAward(AwardFactory.CreateAward(awardType, equityHolder.Id), true);
            new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            var modal = GrantDetailsActions.CancelReplaceGrant();
            Assert.That(modal.GrantDateAsDateTime, Is.EqualTo(award.GrantDate));
            Assert.That(modal.AwardNumber, Is.EqualTo(award.AwardNumber));
            Assert.That(modal.AwardType, Is.EqualTo(award.AwardType));
        }

        // Bug 31492:UX - UE on Cancel/Replace grant -- fixed
        // Bug 31574:UX - Outstanding Shares on Cancel/Replace grant modal may be incorrect
        [Priority(1)]
        [TestCase(30417, AwardType.ISO, AwardType.NQSO, GrantActionSetup.None)]
        [TestCase(30418, AwardType.NQSO, AwardType.CSAR, GrantActionSetup.None)]
        [TestCase(30419, AwardType.CSAR, AwardType.SSAR, GrantActionSetup.None)]
        [TestCase(30420, AwardType.SSAR, AwardType.RSA, GrantActionSetup.None)]
        [TestCase(30421, AwardType.RSA, AwardType.RSP, GrantActionSetup.None)]
        [TestCase(30422, AwardType.RSP, AwardType.RSU, GrantActionSetup.None)]
        [TestCase(30423, AwardType.RSU, AwardType.CRSU, GrantActionSetup.None)]
        [TestCase(30424, AwardType.CRSU, AwardType.PSSM, GrantActionSetup.None)]
        [TestCase(30425, AwardType.PSSM, AwardType.PSUM, GrantActionSetup.None)]
        [TestCase(30426, AwardType.PSUM, AwardType.CPSUM, GrantActionSetup.None)]
        [TestCase(30427, AwardType.CPSUM, AwardType.PNQ, GrantActionSetup.None)]
        [TestCase(30428, AwardType.PNQ, AwardType.ISO, GrantActionSetup.None)]

        [TestCase(30429, AwardType.ISO, AwardType.NQSO, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30430, AwardType.NQSO, AwardType.CSAR, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30431, AwardType.CSAR, AwardType.SSAR, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30432, AwardType.SSAR, AwardType.RSA, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30433, AwardType.RSA, AwardType.RSP, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30434, AwardType.RSP, AwardType.RSU, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30435, AwardType.RSU, AwardType.CRSU, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30436, AwardType.CRSU, AwardType.PSSM, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30437, AwardType.PSSM, AwardType.PSUM, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30438, AwardType.PSUM, AwardType.CPSUM, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30439, AwardType.CPSUM, AwardType.PNQ, GrantActionSetup.AcceptanceRequested)]
        [TestCase(30440, AwardType.PNQ, AwardType.ISO, GrantActionSetup.AcceptanceRequested)]

        [TestCase(30441, AwardType.ISO, AwardType.NQSO, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30442, AwardType.NQSO, AwardType.CSAR, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30443, AwardType.CSAR, AwardType.SSAR, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30444, AwardType.SSAR, AwardType.RSA, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30445, AwardType.RSA, AwardType.RSP, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30446, AwardType.RSP, AwardType.RSU, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30447, AwardType.RSU, AwardType.CRSU, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30448, AwardType.CRSU, AwardType.PSSM, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30449, AwardType.PSSM, AwardType.PSUM, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30450, AwardType.PSUM, AwardType.CPSUM, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30451, AwardType.CPSUM, AwardType.PNQ, GrantActionSetup.AcceptanceRequired)]
        [TestCase(30452, AwardType.PNQ, AwardType.ISO, GrantActionSetup.AcceptanceRequired)]

        public void GrantCreateCancelReplace(int TC, AwardType grantType, AwardType repricedType, GrantActionSetup actionSetup)
        {
            var planId = TestData.PlanId.OptionPlan;
            var planName = TestData.PlanName.OptionPlan;
            var vestingTemplateId = TestData.VestingTemplateId.OneYear;
            var vestingTemplateName = TestData.VestingTemplateName.OneYear;
            var performanceCycleId = TestData.PerformanceCycleId.OneMonthCycle;
            var performanceCycleName = TestData.PerformanceCycleName.OneMonthCycle;
            var today = DateTime.Today;
            var expirationDate = DateTime.Today.AddYears(10);
            var performanceTreatmentType = PerformanceTreatmentType.Market;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateAward(grantType, equityHolder.Id, planId, vestingTemplateId, performanceCycleId);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetailsProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetailsProfile.Load();
            var modal = GrantDetailsActions.CancelReplaceGrant();
            modal.SelectNewGrantType(repricedType);
            modal.EnterModificationDate(today);
            modal.EnterVestingScheduleStartDate(today);
            modal.SelectPlan(planName);
            modal.SelectVestingTemplate(vestingTemplateName);
            modal.EnterNewSharesGranted("50");
            if (modal.ExpirationDateDisplayed) modal.EnterExpirationDate(expirationDate);
            modal.EnterNewGrantPrice("5");
            modal.SelectGrantActionSetup(actionSetup);
            modal.SelectGrantPackageCode("None");

            if (new[] { AwardType.PSUM, AwardType.PSSM, AwardType.CPSUM }.Contains(repricedType))
            {
                modal.SelectPerformanceTreatmentType(performanceTreatmentType);
                modal.EnterMetricName("Metric name");
            }

            if (new[] { AwardType.PNQ }.Contains(repricedType))
            {
                modal.SelectPerformanceTreatmentType(performanceTreatmentType);
                modal.SelectPerformanceCycleParameter(performanceCycleName);
            }
            modal.SaveAndExit<GrantDetailsProfile>();

            var list = GrantsList.Load();
            list.Grid.FilterReset();
            list.FilterByParticipantId(equityHolder.EquityHolderCode);

            var index1 = list.Grid.IndexOf(Column.GrantType, grantType.GetDescription());
            var index2 = list.Grid.IndexOf(Column.GrantType, repricedType.GetDescription());
            var newGrantNumber = list.Grid.GetRow(index2)[Column.GrantNumber];
            Assert.That(list.Grid.GetRow(index1)[Column.GrantStatus], Is.EqualTo("Active"));
            Assert.That(list.Grid.GetRow(index2)[Column.GrantStatus], Is.EqualTo("Pending"));

            list.Grid.SelectRow(index2);
            GrantsListActions.ActivateSelectedPendingAndConfirm();
            index1 = list.Grid.IndexOf(Column.GrantType, grantType.GetDescription());
            index2 = list.Grid.IndexOf(Column.GrantType, repricedType.GetDescription());
            Assert.That(list.Grid.GetRow(index1)[Column.GrantStatus], Is.EqualTo("Repriced"));
            Assert.That(list.Grid.GetRow(index2)[Column.GrantStatus], Is.EqualTo("Active"));

            var linkedReGrant = list.Open(index1).LinkedReGrant;
            Assert.That(linkedReGrant, Does.Contain(repricedType.StripPerformanceAwardType().GetDescription()));
            Assert.That(linkedReGrant, Does.Contain(newGrantNumber));
        }

        [Priority(3)]
        [TestCase(16679, AwardType.ISO, "Four Year 25%")]
        [TestCase(16687, AwardType.NQSO, "Four Year 25%")]
        [TestCase(16703, AwardType.SSAR, "Four Year 25%")]
        [TestCase(16695, AwardType.CSAR, "Four Year 25%")]
        [TestCase(16767, AwardType.PNQ, "Four Year 25%")]
        [TestCase(16727, AwardType.RSU, "Four Year 25%")]
        [TestCase(16711, AwardType.RSA, "Four Year 25%")]
        [TestCase(16719, AwardType.RSP, "Four Year 25%")]
        [TestCase(16735, AwardType.CRSU, "Four Year 25%")]
        [TestCase(16759, AwardType.CPSUM, "Cliff Vesting After 5")]
        [TestCase(16743, AwardType.PSSM, "Four Year 25%")]
        [TestCase(16751, AwardType.PSUM, "Cliff Vesting After 5")]
        public void TestModification(int tc, AwardType awardType, string vestingTemplate)
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime newAwardDate = DateTime.Today.AddDays(-3);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            int vestingTemplateId = ApiClient.GetVestingTemplates().First(t => t.ScheduleName == vestingTemplate).Id;
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            award.SetSharesGranted(numSharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            modificationDialog.SelectNewGrantType("RSA");
            modificationDialog.EnterModificationDate(newAwardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(newAwardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(vestingTemplate);
            modificationDialog.EnterNewSharesGranted("50");
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.SaveAndExit();

            // Activate the new grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectAllWhere(Column.GrantStatus, "Pending");
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Details page for the original grant
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check the grant status
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));

            // Open the Cancellations page
            GrantDetailsCancellations cancellationsPage = GrantDetailsTabBar.OpenCancellations();
            var cancellationLines = cancellationsPage.Items;

            // Check if the cancellation reason is "Modification" for every cancellation
            Assert.That(cancellationLines, Is.Not.Empty);
            Assert.That(cancellationLines.Select(x => x.Reason), Is.All.EqualTo("Modification"));

            // Check if the cancellation dates match the new grant date
            Assert.That(cancellationLines.Select(x => DiabloHelper.ParseDate(x.CancellationDate)), Is.All.EqualTo(newAwardDate));

            // Check if the total number of cancelled shares equals the number of shares granted
            Assert.That(cancellationLines.Sum(item => item.SharesCancelled), Is.EqualTo(numSharesGranted));
        }

        [Test]
        [Priority(3)]
        public void UseOriginalVestingScheduleCheckboxIsEnabledWhenSharesVestedIsZero_TC31083()
        {
            int numSharesGranted = 96;
            DateTime awardWithoutVestedSharesDate = DateTime.Today.AddMonths(-6);
            DateTime awardWithVestedSharesDate = DateTime.Today.AddYears(-1).AddMonths(-6);

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant without vested shares
            var awardWithoutVestedShares = AwardFactory.CreateNQSO(equityHolderId, planId, TestData.VestingTemplateId.FourYear25, awardWithoutVestedSharesDate);
            awardWithoutVestedShares.SharesGranted = numSharesGranted;
            awardWithoutVestedShares = TestTemporaryEntities.CreateAndGetAward(awardWithoutVestedShares, true);

            // Create a grant with vested shares
            var awardWithVestedShares = AwardFactory.CreateNQSO(equityHolderId, planId, TestData.VestingTemplateId.FourYear25, awardWithVestedSharesDate);
            awardWithVestedShares.SharesGranted = numSharesGranted;
            awardWithVestedShares = TestTemporaryEntities.CreateAndGetAward(awardWithVestedShares, true);

            // Open the Details page for the grant without vested shares
            var grantDetailsPage = new GrantDetailsProfile(Driver, "NQSO", awardWithoutVestedShares.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification dialog and verify that the check box is enabled
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            Assert.True(modificationDialog.UseOriginalVestingSchedule.Enabled);

            // Open the Details page for the grant with vested shares
            grantDetailsPage = new GrantDetailsProfile(Driver, "NQSO", awardWithVestedShares.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification dialog and verify that the check box is enabled
            modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            Assert.False(modificationDialog.UseOriginalVestingSchedule.Enabled);
        }

        [Test]
        [Priority(2)]
        public void ReplacingNQSOWithVestedShares_TC30551()
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            DateTime newAwardDate = DateTime.Today;
            int numSharesVested = numSharesGranted / 4;

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateNQSO(equityHolderId, planId, TestData.VestingTemplateId.FourYear25, awardDate);
            award.SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, "NQSO", award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            modificationDialog.SelectNewGrantType("NQSO");
            modificationDialog.EnterModificationDate(newAwardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(awardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(TestData.VestingTemplateName.FourYear25);
            modificationDialog.EnterNewSharesGranted(numSharesGranted.ToString());
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.EnterExpirationDate(DiabloHelper.Date(DateTime.Today.AddYears(30)));
            modificationDialog.SaveAndExit();

            // Activate the new grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectAllWhere(Column.GrantStatus, "Pending");
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Details page for the new grant and check the number of vested shares
            GrantsList.OpenFirst(Column.GrantStatus, "Active");
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVested));

            // Open the Details page for the original grant and check the number of vested shares
            grantDetailsPage = new GrantDetailsProfile(Driver, "NQSO", award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(0));
        }

        [Test]
        [Priority(2)]
        public void TestStatusChanges_TC28826()
        {
            int numSharesGranted = 96;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime newAwardDate = DateTime.Today.AddDays(-14);
            DateTime terminationDate = DateTime.Today.AddDays(-7);
            AwardType awardType = AwardType.RSU;

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, TestData.VestingTemplateId.FourYear25, null, awardDate);
            ((IRestrictedAward)award).SharesGranted = numSharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            modificationDialog.SelectNewGrantType(awardType.GetDescription());
            modificationDialog.EnterModificationDate(newAwardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(newAwardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(TestData.VestingTemplateName.FourYear25);
            modificationDialog.EnterNewSharesGranted("50");
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.SaveAndExit();

            // Activate the new grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
            GrantsList.Grid.FilterBy(Column.SharesGranted, "50");
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            GrantsList.Grid.SelectAll();
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Details page for the new grant and check its status
            grantDetailsPage = GrantsList.Open(0);
            int newAwardId = grantDetailsPage.Id;
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Active"));

            // Open the Details page for the original grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));

            // Terminate the participant
            var participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the new grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, newAwardId, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Inactive"));

            // Open the Details page for the original grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));

            // Undo termination
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage).Load();
            var historyDialog = participantDetailsPage.OpenStatusHistory();
            historyDialog.Items.Last().Delete();
            historyDialog.Save();

            // Open the Details page for the new grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, newAwardId, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Active"));

            // Open the Details page for the original grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));

            // Terminate the participant again
            participantDetailsPage = new ParticipantDetailsProfile(Driver, equityHolderId, SecuredPage).Load();
            participantDetailsPage.Terminate(terminationDate, TermReason.Involuntary);

            // Open the Details page for the new grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, newAwardId, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Inactive"));

            // Open the Details page for the original grant and check its status
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType, award.Id, SecuredPage).Load();
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));
        }

        [Test]
        [Priority(1)]
        public void TestModification_TC30786()
        {
            int sharesGranted = 96;
            int newSharesGranted = 50;
            DateTime awardDate = DateTime.Today.AddMonths(-6);
            DateTime newAwardDate = DateTime.Today.AddDays(-3);
            AwardType awardType = AwardType.RSU;
            string newAwardType = "RSA";
            int vestingTemplateId = TestData.VestingTemplateId.FourYear25;
            string vestingTemplate = TestData.VestingTemplateName.FourYear25;

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            ((IRestrictedAward)award).SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            modificationDialog.SelectNewGrantType(newAwardType);
            modificationDialog.EnterModificationDate(newAwardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(newAwardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(vestingTemplate);
            modificationDialog.EnterNewSharesGranted(newSharesGranted.ToString());
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.SaveAndExit();

            // Activate the new grant
            GrantsList.Load();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectAllWhere(Column.GrantStatus, "Pending");
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Details page for the new grant
            GrantsList.Grid.FilterBy(Column.SharesGranted, newSharesGranted.ToString());
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            grantDetailsPage = GrantsList.Open(0);

            // Check the grant status and number of granted shares
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Active"));
            Assert.That(grantDetailsPage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted));

            // Open the Details page for the original grant
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check the grant status and number of cancelled shares
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(sharesGranted));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(0));
        }

        [Test]
        [Priority(1)]
        public void TestModificationAfterRelease_TC30787()
        {
            int sharesGranted = 96;
            int numSharesVestedAtCancellation = sharesGranted / 4;
            int newSharesGranted = sharesGranted - numSharesVestedAtCancellation;
            DateTime awardDate = DateTime.Today.AddYears(-1).AddMonths(-6);
            DateTime newAwardDate = DateTime.Today.AddDays(-3);
            AwardType awardType = AwardType.RSU;
            string newAwardType = "RSA";
            int vestingTemplateId = TestData.VestingTemplateId.FourYear25;
            string vestingTemplate = TestData.VestingTemplateName.FourYear25;

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            var planId = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolderId, planId, vestingTemplateId, null, awardDate);
            award.AwardNumber = StaticRandom.GetString();
            ((IRestrictedAward)award).SharesGranted = sharesGranted;
            award = TestTemporaryEntities.CreateAndGetAward(award, true);

            // Release vested shares
            ApiClient.CreateMarketPrices(TestData.SecurityId.OptionShares, award.VestingStartDate.AddYears(1).AddDays(4));
            ApiClient.CreateMarketPrices(TestData.SecurityId.OptionShares, award.VestingStopDate.Value.AddDays(4));
            GrantsList.Load();
            ProcessRsEventsPage processRsEventsPage = GrantsListActions.ProcessRsEventsAction();
            processRsEventsPage.SelectEventType(ProcessRsEventsPage.RsEventTypes.VestWithRelease);
            processRsEventsPage.EnterGrantNumber(award.AwardNumber);
            processRsEventsPage.EnterVestStartDate(award.VestingStartDate.AddMonths(-1));
            processRsEventsPage.ViewRecords();
            processRsEventsPage.Grid.FilterReset();
            processRsEventsPage.Grid.SelectWhere(award.AwardNumber, ProcessRsEventsPage.Column.GrantNumber, "GRANT NUMBER");
            new ProcessEventsActions(Driver).ProcessSelectedAndConfirm();

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));

            // Open the Cancel/Replace Grant Modification, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            modificationDialog.SelectNewGrantType(newAwardType);
            modificationDialog.EnterModificationDate(newAwardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(newAwardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(vestingTemplate);
            modificationDialog.EnterNewSharesGranted(newSharesGranted.ToString());
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.SaveAndExit();

            // Activate the new grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.SelectAllWhere(Column.GrantStatus, "Pending");
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            // Open the Details page for the new grant
            GrantsList.FilterByParticipantId(equityHolder.EquityHolderCode);
            GrantsList.Grid.FilterBy(Column.SharesGranted, newSharesGranted.ToString());
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1), "GrantsList.Grid.Count");
            grantDetailsPage = GrantsList.Open(0);

            // Check the grant status and number of shares
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Active"));
            Assert.That(grantDetailsPage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted));

            // Open the Details page for the original grant
            grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Check the grant status and number of shares
            Assert.That(grantDetailsPage.GrantStatus, Is.EqualTo("Repriced"));
            Assert.That(grantDetailsPage.CancelledSharesAsDecimal, Is.EqualTo(newSharesGranted));
            Assert.That(grantDetailsPage.VestedBalanceAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
            Assert.That(grantDetailsPage.VestedReleasedAsDecimal, Is.EqualTo(numSharesVestedAtCancellation));
        }

        [Test]
        [Priority(2)]
        public void ReplaceGrantEditAwardNumber_TC32480()
        {
            var awardDate = new DateTime(2017, 10, 1);
            var newAwardDate = new DateTime(2018, 1, 1);
            var newAwardType = AwardType.PNQ;
            var newAwardNumber = GetNextName();
            var vestingTemplateId = TestData.VestingTemplateId.OneMonth;
            var vestingTemplateName = TestData.VestingTemplateName.OneMonth;

            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreatePNQ(equityHolder.Id, null, vestingTemplateId, null, awardDate);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            var grantDetails = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);

            grantDetails.Load();
            var modal = GrantDetailsActions.CancelReplaceGrant();
            modal.SelectNewGrantType(newAwardType);
            modal.EnterModificationDate(newAwardDate);
            modal.EnterVestingScheduleStartDate(newAwardDate);
            //modal.UseOriginalVestingSchedule.Select();
            modal.SelectPlan(award.PlanName);
            modal.SelectVestingTemplate(vestingTemplateName);
            modal.EnterExpirationDate(new DateTime(2027, 10, 1));
            modal.SelectPerformanceCycleParameter(award.PerformanceSchedule);
            modal.SelectPerformanceTreatmentType(PerformanceTreatmentType.Performance);
            modal.EnterNewSharesGranted("25");
            modal.EnterNewGrantPrice("90");
            modal.SaveAndExit();

            award = ApiClient.GetAward<PNQ>(award.Id);
            var linkedReGrant = ApiClient.GetAward<PNQ>((int)award.LinkedReGrantId);
            var regrantDetails = new GrantDetailsProfile(Driver, linkedReGrant.AwardType, linkedReGrant.Id, SecuredPage);

            var filter = new Dictionary<string, string[]>()
            {
                { Column.GrantNumber, new [] { linkedReGrant.AwardNumber } },
                { Column.ParticipantId, new [] { equityHolder.EquityHolderCode } },
            };

            GrantsList.Reload();
            GrantsList.Grid.FilterReset(filter);
            var selected = GrantsList.Grid.SelectAllWhereEquals(Column.GrantNumber, linkedReGrant.AwardNumber);
            Assert.That(selected, Is.EqualTo(1));
            GrantsListActions.ActivateSelectedPendingAndConfirm();

            regrantDetails.Load();
            regrantDetails.EnterGrantNumber(newAwardNumber);
            GrantDetailsActions.Save();
            regrantDetails.Reload();
            Assert.That(regrantDetails.GrantNumber, Is.EqualTo(newAwardNumber));
        }

        [Test]
        public void ReplaceGrantWithFractionalShares()
        {
            decimal sharesGranted = StaticRandom.GetDecimal(10, 200);
            decimal firstTranche = sharesGranted * 0.3m;
            decimal secondTranche = sharesGranted * 0.7m;
            decimal newSharesGranted = StaticRandom.GetDecimal(10, 200);
            DateTime awardDate = DateTime.Today.AddMonths(-18);
            AwardType awardType = AwardType.RSU;
            AwardType newAwardType = AwardType.RSA;

            // Create a temporary plan
            var plan = PlanFactory.CreateStockIncentivePlan(CompanyId, TestData.SecurityId.OptionShares);
            plan.PlanName = GetNextName();
            plan.SharePrecision = 3;
            plan.Id = TestTemporaryEntities.CreatePlan(plan);

            // Create a temporary participant
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            var equityHolderId = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            // Create a grant
            var award = AwardFactory.CreateAward(awardType, equityHolderId, plan.Id, TestData.VestingTemplateId.TwoYear50, null, awardDate);
            award.SetSharesGranted(sharesGranted);
            award = TestTemporaryEntities.CreateAndGetAward(award, true);
            award.VestingSchedules.Single().VestingSegments[0].Shares = firstTranche;
            award.VestingSchedules.Single().VestingSegments[1].Shares = secondTranche;
            ApiClient.ModifyVestingSchedule(award.VestingSchedules.Single());

            // Open the Details page for the created grant
            var grantDetailsPage = new GrantDetailsProfile(Driver, awardType.GetDescription(), award.Id.ToString(), SecuredPage);
            grantDetailsPage.Load();

            // Open the Cancel/Replace Grant Modification dialog, fill the fields and save
            var modificationDialog = GrantDetailsActions.CancelReplaceGrant();
            Assert.That(modificationDialog.SharesOutstandingAsDecimal, Is.EqualTo(secondTranche).Within(1e-8));
            Assert.That(modificationDialog.SharesVestedAsDecimal, Is.EqualTo(firstTranche).Within(1e-8));
            modificationDialog.SelectNewGrantType(newAwardType);
            modificationDialog.EnterModificationDate(awardDate);
            modificationDialog.EnterVestingScheduleStartDate(DiabloHelper.Date(awardDate));
            modificationDialog.SelectPlan(plan.PlanName);
            modificationDialog.SelectVestingTemplate(TestData.VestingTemplateName.Cliff);
            modificationDialog.EnterNewSharesGranted(newSharesGranted.ToString());
            modificationDialog.EnterNewGrantPrice("5");
            modificationDialog.SaveAndExit();

            // Open the Details page for the new grant
            GrantsList.Load();
            GrantsList.Grid.FilterReset();
            GrantsList.Grid.FilterBy(Column.ParticipantId, equityHolder.EquityHolderCode);
            GrantsList.Grid.FilterBy(Column.GrantType, newAwardType.GetDescription());
            Assert.That(GrantsList.Grid.Count, Is.EqualTo(1));
            grantDetailsPage = GrantsList.Open(0);

            // Check the number of shares granted
            Assert.That(grantDetailsPage.SharesGrantedAsDecimal, Is.EqualTo(newSharesGranted).Within(1e-3));
        }
    }
}