using EM.BusinessLogic.Users;
using Xunit;

namespace EM.Tests.BusinessObjectTests.Users
{
    public class RoleTests : BaseTest
    {
        

        public RoleTests()
        {
            
        }

        [Fact]
        [Trait("TestCategory", "UnitTest")]
        public void ProxyCompanyRequiredTest()
        {
            var role = new Role(UserRepository);
            role.ProxyEquityHolderRequired = true;
            Assert.Equal(true,role.ProxyCompanyRequired);
        }

    }
}
