using EM.BusinessLogic.Awards;
using EM.BusinessLogic.Equityholders;
using EM.Tests.Core;
using EM.Tests.Core.Factory;
using EM.Tests.UI.Model.Diablo.Administration.Grants.GrantDetailsTabs;
using EM.Tests.UI.TestBase;
using NUnit.Framework;
using Assert = NUnit.Framework.Assert;

namespace EM.Tests.UI.Admin.Grants
{
    public class EditPsub : BaseDiabloTest
    {
        GrantDetailsProfile grantProfile;
        EquityHolder equityHolder;
        PSUB award;

        [OneTimeSetUp]
        public void OneTimeSetUp()
        {
            equityHolder = EquityHolderFactory.CreateEquityHolder(CompanyId);
            equityHolder.Id = FixtureTemporaryEntities.CreateEquityHolder(equityHolder);

            award = AwardFactory.CreatePSUB(equityHolder.Id);
            award.AwardNumber = StaticRandom.GetString();
            award = FixtureTemporaryEntities.CreateAndGetAward(award);
        }

        [SetUp]
        public void SetUp()
        {
            grantProfile = new GrantDetailsProfile(Driver, award.AwardType, award.Id, SecuredPage);
        }

        /// <summary>
        /// Open PSU Created enter Perf Schedule to Performance Vest
        /// 
        /// Create PSUB with Perf Cycle as Diablo Project	
        /// Use Cliff Vesting After 5.	
        /// Open PSUB Created enter Perf Schedule to Performance Vest II     
        /// 
        /// Changed Successfully
        /// </summary>
        [Test]
        [Priority(1)]
        public void OpenPsubEnterPerfScheduleToPerformanceVest_TC16626()
        {
            var value = TestData.PerformanceCycleName.PerformanceVest2;
            grantProfile.Load().SelectPerformanceCycle(value);
            GrantDetailsActions.Save();
            grantProfile.Load();
            Assert.That(grantProfile.PerformanceCycle, Is.EqualTo(value));
        }
    }
}
