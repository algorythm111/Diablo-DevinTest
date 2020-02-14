using EM.Entities.Companies;
using EM.Services.Security;
using Xunit;

namespace EM.Tests.SecurityTests
{
    
    public class IPTests : BaseTest
    {
        

        public IPTests()
        {
            
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsValidIPTest()
        {
            var validator = new IPValidator(UserRepository);
            bool result = validator.IPVerified("127.0.0.1","192.168.1.1", "127.0.0.1", 0, 0);
            Assert.Equal(true,result);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsValidIPClientTest()
        {
            var validator = new IPValidator(UserRepository);
            bool result = validator.IPVerified("8.8.8.8", "127.0.0.1", "127.0.0.1", 0, 0);
            Assert.Equal(true, result);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsInvalidIPTest()
        {
            var validator = new IPValidator(UserRepository);
            bool result = validator.IPVerified("127.0.0.1", "192.168.1.1", "::1", 0, 0);
            Assert.Equal(false, result);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IPWhitelistedTrueTest()
        {
            int companyId = 106371; // ABCC
            int roleId = 22; // SOA
            string ip = "192.168.25.15";

            var entity = new EMS_ALLOWABLE_LOGIN_IP_ADDR();
            entity.ALLOWABLELOGINIPADDRESS = ip;
            entity.COMPANYID = companyId;
            entity.ROLEID = roleId;
            Database.EMS_ALLOWABLE_LOGIN_IP_ADDR.Add(entity);
            Database.SaveChanges();

            var validator = new IPValidator(UserRepository);
            var success = validator.IPWhitelisted(ip, companyId, roleId);


            Database.EMS_ALLOWABLE_LOGIN_IP_ADDR.Remove(entity);
            Database.SaveChanges();

            Assert.Equal(true,success);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IPWhitelistedMissingTest()
        {
            int companyId = 106371; // ABCC
            int roleId = 22; // SOA
            var validator = new IPValidator(UserRepository);
            var success = validator.IPWhitelisted("127.0.0.1", companyId, roleId);
            Assert.Equal(true, success);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IPWhitelistedFailByIPTest()
        {
            int companyId = 106371; // ABCC
            int roleId = 22; // SOA
            string ip = "192.168.25.25";

            var entity = new EMS_ALLOWABLE_LOGIN_IP_ADDR();
            entity.ALLOWABLELOGINIPADDRESS = ip;
            entity.COMPANYID = companyId;
            entity.ROLEID = roleId;
            Database.EMS_ALLOWABLE_LOGIN_IP_ADDR.Add(entity);
            Database.SaveChanges();

            var validator = new IPValidator(UserRepository);
            var success = validator.IPWhitelisted("10.10.0.15", companyId, roleId);

            Database.EMS_ALLOWABLE_LOGIN_IP_ADDR.Remove(entity);
            Database.SaveChanges();

            Assert.Equal(false, success);
        }

    }
}
