using System;
using System.Collections.Generic;
using System.Net.Http;
using EM.DTO;
using EM.DTO.CapControls;
using EM.Services.Controllers;
using EM.Services.Mappings;
using EM.Tests.Fixtures;
using EM.Tests.Helpers;
using EM.Utilities.Extensions;
using Newtonsoft.Json;
using Xunit;

namespace EM.Tests.APIControllerTests
{
    public class CapControlsControllerTests : BaseTest
    {
        public CapControlsControllerTests()
        {
            AutomapperFixture.Initialize();
        }
        
        private int testCompany = 106371; // ABCC Sample Company
        private int testRole = 22; // SOA

        [Fact]
        [Trait("TestCategory", "IntegrationTest")]
        public void GetLastUpdateData()
        {
            var setup = SessionScaffolder;
            var suid = setup.DirectSessionGeneration(DefaultUser);
            setup.Setup(suid, testRole.ToInt(), testCompany.ToInt());

            var context = new ContextGenerator().GenerateControllerContext(suid);
            var controller = new CapControlsController(CapControlsRepository, CompanyRepository, UserRepository) { ControllerContext = context };

            var response = controller.GetCapTableAnalyticsLastTransferData();
            //var result = response.Content.ReadAsAsync<MetaData<List<EquityHolderDTO>>>().Result;
            //var result = response.Result;
           
            //Assert.Equal(10, result.Data.Count);
            Assert.False(response == null);
            Assert.True(response.IsSuccessStatusCode == true);

            setup.CleanupSession(suid);
        }
    }
}
