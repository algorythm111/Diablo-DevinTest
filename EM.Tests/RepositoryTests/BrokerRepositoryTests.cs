using Xunit;

namespace EM.Tests.RepositoryTests
{

    public class BrokerRepositoryTests : BaseTest
    {
        [Fact]
        public void GetBrokerDetailById()
        {
            int brokerId = 152804;

            var broker = BrokerRepository.GetBrokerById(brokerId);
            Assert.Equal(broker.Id, brokerId);
        }

        [Fact]
        public void GetCompanyBroker()
        {
            int brokerId = 152804;
            int companyId = 152718;

            var broker = BrokerRepository.GetCompanyBrokerSettings(brokerId, companyId, true);
            Assert.Equal(broker.BrokerId, brokerId);
        }

        [Fact]
        public void GetAdvisorByIdTest()
        {
            int advId = 140; // jmayer
            var advisor = BrokerRepository.GetAdvisorById(advId);
            Assert.NotNull(advisor);
            // obfuscation kills everything else
        }
    }
}
