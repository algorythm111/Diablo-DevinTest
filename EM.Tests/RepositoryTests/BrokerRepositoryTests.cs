using Xunit;

namespace EM.Tests.RepositoryTests
{

    public class BrokerRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBrokerDetailById()
        {
            int brokerId = 152804;

            var broker = BrokerRepository.GetBrokerById(brokerId);
            Assert.Equal(broker.Id, brokerId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetCompanyBroker()
        {
            int brokerId = 152804;
            int companyId = 152718;

            var broker = BrokerRepository.GetCompanyBrokerSettings(brokerId, companyId, true);
            Assert.Equal(broker.BrokerId, brokerId);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetAdvisorByIdTest()
        {
            int advId = 140; // jmayer
            var advisor = BrokerRepository.GetAdvisorById(advId);
            Assert.NotNull(advisor);
            // obfuscation kills everything else
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetBrokerRelationTest()
        {
            var relation = BrokerRepository.GetBrokerRelation(118440);
            relation = BrokerRepository.GetBrokerRelation(153940);
            relation = BrokerRepository.GetBrokerRelation(138918);
            relation = BrokerRepository.GetBrokerRelation(153026);
            relation = BrokerRepository.GetBrokerRelation(116237);
        }
    }
}
