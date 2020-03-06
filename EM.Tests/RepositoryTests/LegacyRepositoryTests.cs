using System.Linq;
using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    
    public class LegacyRepositoryTests : BaseTest
    {
        

        public LegacyRepositoryTests()
        {
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterSessionVarTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            string key = "TESTKEY";
            string value = "TESTVALUE";
            LegacyRepository.RegisterSessionVar(suid,key,value);

            var entity = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.KEY == key);
            Assert.NotNull(entity);
            Assert.Equal(value,entity.VALUE);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RegisterSessionVarEmptyTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            string key = "TESTKEY";
            string value = "";
            LegacyRepository.RegisterSessionVar(suid, key, value);

            var entity = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.KEY == key);
            Assert.Null(entity);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ReadSessionVarTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);

            string key = "TESTKEY";
            string value = "TESTVALUE";
            LegacyRepository.RegisterSessionVar(suid, key, value);

            var testValue = LegacyRepository.ReadSessionVar(suid, key);
            Assert.Equal(value,testValue);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void ReadSessionVarMissingTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            string key = "TESTKEY";
            string value = "TESTVALUE";
            LegacyRepository.RegisterSessionVar(suid, key, value);

            var testValue = LegacyRepository.ReadSessionVar(suid, "IDONTEXIST");
            Assert.Equal("", testValue);

            setup.CleanupSession(suid);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void RemoveSessionVarTest()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            

            string key = "TESTKEY";
            string value = "TESTVALUE";
            LegacyRepository.RegisterSessionVar(suid, key, value);

            var entity = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.KEY == key);
            Assert.NotNull(entity);

            LegacyRepository.RemoveSessionVar(suid,key);

            var removedEntity = Database.BS__EMS_WEB_SITE_SESSION_VARS.FirstOrDefault(x => x.KEY == key);
            Assert.Null(removedEntity);

            setup.CleanupSession(suid);
        }

    }
}
