using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class PartnerItegrationRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetPartnerIdByUserIdTest()
        {
            int userId = 4053563; //LOGINID: PARTNERAPI_TDA
            var partnerId = PartnerIntegrationRepository.GetPartnerIdByUserId(userId);
            Assert.NotNull(partnerId);
            Assert.Equal(10, partnerId.Value);
        }
    }
}