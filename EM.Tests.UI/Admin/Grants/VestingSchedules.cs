using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.Model.Diablo.Administration.Participants.Tabs;
using EM.Tests.UI.Model.Diablo.Enums;
using EM.Tests.UI.TestBase;
using EM.Utilities.Extensions;
using NUnit.Framework;
using System;
using EM.Tests.Core;
using EM.Tests.Core.Enums;
using EM.Tests.Core.Factory;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class VestingSchedules : BaseDiabloTest
    {
        GrantDetailsVestingSchedule vestSch;
        ParticipantDetailsProfile ppt;

        [SetUp]
        public void SetUp()
        {
            var equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            var award = AwardFactory.CreateISO(equityHolder.Id, awardDate: DateTime.Today);
            award = FixtureTemporaryEntities.CreateAndGetAward(award);

            vestSch = new GrantDetailsVestingSchedule(Driver, award.AwardType.GetDescription(), award.Id.ToString(), SecuredPage);
            ppt = new ParticipantDetailsProfile(Driver, equityHolder.Id, SecuredPage);
        }

        [Test]
        [Priority(2)]
        public void VestingSchedulePersistsWhenParticipantIsTermedSameAsNewVestScheduleAsOfDate_TC27568()
        {
            var date = DateTime.Today.AddDays(1);

            vestSch.Load();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(date).Save();
            ppt.Load().Terminate(date, TermReason.Voluntary);
            var scheduleDates = vestSch.Load().ScheduleDatesAsDateTime;
            Assert.That(scheduleDates.Count, Is.EqualTo(2));
            Assert.That(scheduleDates, Does.Contain(date));
        }

        [Test]
        [Priority(2)]
        public void VestingSchedulePersistsWhenTransferAgentAccountNumIsSaved_TC27569()
        {
            var date = DateTime.Today.AddDays(1);

            vestSch.Load();
            VestingScheduleMaintenanceActions.NewVestingSchedule().EnterDate(date).Save();
            ppt.Load().EnterTransferAgentAccountNum("TC27569");
            ParticipantDetailsActions.Save();

            var scheduleDates = vestSch.Load().ScheduleDatesAsDateTime;
            Assert.That(scheduleDates.Count, Is.EqualTo(2));
            Assert.That(scheduleDates, Does.Contain(date));
        }
    }
}
