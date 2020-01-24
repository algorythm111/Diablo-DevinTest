using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class SchemaPropertiesRepositoryTests : BaseTest
    {
        [Fact]
        [Trait("Category", "Integration Test")]
        public void GetSchemaProperties001Test()
        {
            var properties = SchemaPropertiesRepository.GetSchemaProperties("ENGSPL1");
            Assert.NotNull(properties);
        }
        [Fact]
        [Trait("Category", "Integration Test")]
        public void GetSchemaProperties002Test()
        {
            var properties = SchemaPropertiesRepository.GetSchemaProperties("abc");
            Assert.NotNull(properties);
        }
    }
}