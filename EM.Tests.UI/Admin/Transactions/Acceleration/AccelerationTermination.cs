using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.BusinessLogic.Plans.Enums;
using EM.Tests.UI.Model.Diablo;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using System.Linq;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Transactions
{
    public class AccelerationTermination : BaseDiabloTest
    {
        PSUM psum;
        PSSM pssm;

        EquityHolder equityHolder;
        int vestingTemplateId;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            vestingTemplateId = ApiClient.GetVestingTemplates().Single(x => x.ScheduleName == TestData.VestingTemplateName.TwoMonth50).Id;
        }

        [Test]
        [Priority(2)]
        public void TerminationWithAccelerationPsumAndPssmMultipleTrancheBeforeAnyVesting_TC16161()
        {
            CreateAndActivate(DateTime.Today.AddDays(-2), vestingTemplateId);
            TerminateWithAcceleration(0);
        }

        [Test]
        [Priority(2)]
        public void TerminationWithAccelerationPsumAndPssmWithSingleTranche_TC16162()
        {
            CreateAndActivate(DateTime.Today.AddDays(-2), TestData.VestingTemplateId.OneMonth);
            TerminateWithAcceleration(0);
        }

        [Test]
        [Priority(2)]
        public void TerminationWithAccelerationPsumAndPssmMultipleTrancheAfterOneVestingTranche_TC16163()
        {
            CreateAndActivate(DateTime.Today.AddDays(-45), vestingTemplateId);
            TerminateWithAcceleration(50);
        }

        void CreateAndActivate(DateTime vestingStartDate, int vestingTemplateId)
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = TestTemporaryEntities.CreateEquityHolder(equityHolder);

            psum = AwardFactory.CreatePSUM(equityHolder.Id, null, vestingTemplateId, DateTime.Today.AddDays(-15));
            psum.AwardNumber = GetNextName();
            psum.ReleaseAtTermination = true;
            psum.VestingStartDate = vestingStartDate;
            psum = TestTemporaryEntities.CreateAndGetAward(psum, true);

            pssm = AwardFactory.CreatePSSM(equityHolder.Id, null, vestingTemplateId, DateTime.Today.AddDays(-15));
            pssm.AwardNumber = GetNextName();
            pssm.ReleaseAtTermination = true;
            pssm.VestingStartDate = vestingStartDate;
            pssm = TestTemporaryEntities.CreateAndGetAward(pssm, true);
        }

        void TerminateWithAcceleration(int expectedVestedBalance)
        {
            var details1 = new GrantDetailsProfile(Driver, psum.AwardType, psum.Id, SecuredPage).Load();
            details1.SelectForCauseTerminationAction(TerminationAction.Accelerate.GetDescription());
            Assert.That(details1.OutstandingSharesAsDecimal, Is.EqualTo(100 - expectedVestedBalance));
            GrantDetailsActions.Save();

            var details2 = new GrantDetailsProfile(Driver, pssm.AwardType, pssm.Id, SecuredPage).Load();
            details2.SelectForCauseTerminationAction(TerminationAction.Accelerate.GetDescription());
            Assert.That(details2.OutstandingSharesAsDecimal, Is.EqualTo(100 - expectedVestedBalance));
            GrantDetailsActions.Save();

            var participantPage = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
            participantPage.Load();
            participantPage.Terminate(DiabloHelper.Date(DateTime.Now.AddDays(-5)), TermReason.ForCause.GetDescription());

            details1 = new GrantDetailsProfile(Driver, psum.AwardType, psum.Id, SecuredPage).Load();
            Assert.That(details1.OutstandingSharesAsDecimal, Is.EqualTo(0)); // 0 ?

            var details1v = new GrantDetailsVestingSchedule(Driver, psum.AwardType.GetDescription(), psum.Id.ToString(), SecuredPage).Load();
            Assert.That(details1v.ScheduleDates.Count, Is.EqualTo(2));

            details2 = new GrantDetailsProfile(Driver, pssm.AwardType, pssm.Id, SecuredPage).Load();
            Assert.That(details2.OutstandingSharesAsDecimal, Is.EqualTo(0)); // 0 ?

            var details2v = new GrantDetailsVestingSchedule(Driver, pssm.AwardType.GetDescription(), pssm.Id.ToString(), SecuredPage).Load();
            Assert.That(details2v.ScheduleDates.Count, Is.EqualTo(2));
        }
    }
}