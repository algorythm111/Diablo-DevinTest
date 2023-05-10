using System.Collections.Generic;
using System.Security.Claims;
using EM.Identity.Claims;
using EM.Services.Helpers;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.SecurityTests
{
    
    public class SessionTests : BaseTest
    {

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void LoadSessionValuesTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var claims = new List<Claim>();
            claims.Add(new Claim(CustomClaimTypes.SUID, suid));
            var id = new ClaimsIdentity(claims, "UnitTestAuth");
            var enrichedId = id.Enrich();
            var sessionVars = enrichedId.CreateSessionValues();

            Assert.NotNull(sessionVars);
            Assert.False(sessionVars.LoginID.Trim() == "");
            Assert.False(sessionVars.SUID.Trim() == "");
            Assert.False(sessionVars.SessionID == 0);


            setup.CleanupSession(suid);
        }
    }
}
