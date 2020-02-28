using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class FeatureRepositoryTests : BaseTest
    {
        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsFeatureEnabledTest()
        {
            var result = FeatureRepository.IsFeatureEnabled(1, 151377);
            Assert.NotNull(result);
            Assert.True(result.Enabled);
            Assert.True(result.IsPartnerFeature);
            Assert.Contains(10, result.PartnerIds);
        }

    }
}