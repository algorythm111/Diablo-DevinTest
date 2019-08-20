using Xunit;

namespace EM.Tests.RepositoryTests
{
    public class SchemaPropertiesRepositoryTests : BaseTest
    {
        [Fact]
        public void GetSchemaProperties001Test()
        {
            var properties = SchemaPropertiesRepository.GetSchemaProperties("ENGSPL1");
            Assert.NotNull(properties);
        }
        [Fact]
        public void GetSchemaProperties002Test()
        {
            var properties = SchemaPropertiesRepository.GetSchemaProperties("abc");
            Assert.NotNull(properties);
        }

        [Fact]
        public void GetSchemaPropertyValueByName()
        {
            var value = SchemaPropertiesRepository.GetSchemaPropertyValueByName("ENABLE_CASH_ACCRUED", "OFF");
            Assert.Equal("OFF", value);
        }
    }
}