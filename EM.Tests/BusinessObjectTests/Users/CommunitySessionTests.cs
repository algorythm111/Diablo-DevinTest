using EM.BusinessLogic.Users;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Users
{
    public class CommunitySessionTests : BaseTest
    {
        
        private int _testRole = 22; // soa
        private int _testCompany = 106371; // abcc

        public CommunitySessionTests()
        {
            
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void PayloadCreationTest()
        {
            var setup = SessionScaffolder;
            string suid = SessionSetup();
            var session = UserRepository.FindUserSessionDetailBySUID(suid);

            var community = new CommunitySession(UserRepository,LegacyRepository,session);
            community.Register();

            var payload = community.Payload;
            setup.CleanupSession(suid);

            Assert.NotEmpty(payload);

        }


        private string SessionSetup()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, _testRole, _testCompany);
            return suid;
        }

    }
}
