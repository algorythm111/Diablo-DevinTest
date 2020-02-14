using EM.Tests.Helpers;
using Xunit;

namespace EM.Tests.RepositoryTests
{
    
    public class SiteRepositoryTests : BaseTest
    {
        

        public SiteRepositoryTests()
        {
            
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetMenuItemsTest()
        {
            int companyId = 106371; // ABCC sample
            int roleId = 22; // soa

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            
            setup.Setup(suid, roleId, companyId);

            var menus = SiteRepository.GetMenuItems(suid, companyId);
            setup.CleanupSession(suid);

            // should be 8 header items. brittle test as we add new test routes
            Assert.Equal(6, menus.Count);
        }

        [Fact(Skip = "Ignore")]
        [Trait("TestCategory", "IntegrationTest")]
        public void SearchForLinksTest()
        {
            int companyId = 106371; // ABCC sample
            int roleId = 22; // soa

            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            
            
            setup.Setup(suid, roleId, companyId);
            string searchPrefix = "001";

            var links = SiteRepository.SearchForLinks(suid, companyId, searchPrefix, 10);
            setup.CleanupSession(suid);

            Assert.Equal(1,links.Count);
            Assert.Equal("Participant Detail: Buddy Holly(00123456): Active, Employee, Non-Director",links[0].NavigationText);

        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetChannelPartnerIdNoVanityTest()
        {
            var id = SiteRepository.GetChannelPartnerId("www");
            Assert.Equal(0,id);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetChannelPartnerIdWithVanityTest()
        {
            var id = SiteRepository.GetChannelPartnerId("comp1");
            Assert.Equal(139981, id);
        }


        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsNameReservedTest()
        {
            var reserved = SiteRepository.IsNameReserved("www");
            Assert.Equal(true,reserved);
        }

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void IsNameReservedFalseTest()
        {
            var reserved = SiteRepository.IsNameReserved("blahblahblah");
            Assert.Equal(false, reserved);
        }

 
    }
}
