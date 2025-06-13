using EM.Entities;
using EM.LegacyBridge;
using System;
using System.Linq;
using Xunit;

namespace EM.Tests.LegacyBridgeTests
{
    public class LegacySessionTests : BaseTest
    {
        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterSessionVarTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var legacySession = LegacyRepository;
            legacySession.RegisterSessionVar(suid, "foo", "bar");
            legacySession.RegisterSessionVar(suid, "foo", "bar");
            legacySession.RegisterSessionVar(suid, "foo", "bar");

            // did it only register once?
            using (var context = new OracleContext())
            {
                int count = context.BS__EMS_WEB_SITE_SESSION_VARS.Count(x => x.KEY == "foo");
                Assert.Equal(1,count);
            }

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ReadSessionVarTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            var legacySession = LegacyRepository;
            legacySession.RegisterSessionVar(suid, "foo", "bar");

            var test = legacySession.ReadSessionVar(suid, "foo");
            Assert.Equal("bar",test);

            setup.CleanupSession(suid);

        }

        
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public void EncryptDecryptTest()
        {
            var input = DateTime.Now.ToString();
            var encrypted = LegacyCryptoHelper.Encrypt(input);
            var decrypted = LegacyCryptoHelper.Decrypt(encrypted);
            Assert.Equal(input, decrypted);
            Assert.NotEqual(encrypted, decrypted);
        }
    }
}
