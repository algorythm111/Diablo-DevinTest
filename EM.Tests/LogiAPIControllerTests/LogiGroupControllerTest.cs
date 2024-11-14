using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Users;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.Services.Controllers.LogiApiControllers;
using EM.Tests.Helpers;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Http;
using Xunit;

namespace EM.Tests.LogiAPIControllerTests
{
    public class LogiGroupControllerTest : BaseTest
    {
        private const string GROUP_ID = "51332f60-bbf8-4783-abbb-4d18fdc10c90"; //Group Name: ESPP Employee 

        private readonly ILogiGroupService _logiGroupService;
        public LogiGroupControllerTest()
        {
            _logiGroupService = Substitute.For<ILogiGroupService>();
        }
        [Trait("TestCategory", "IntegrationTest")]
        [Fact(Skip = "Used for testing api only.")]
        public async Task GetGroupMembers_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();

            //Act.
            var response = await ctrl.GetGroupMembers(GROUP_ID);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task AddGroupMembers_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();
            Guid[] arrAccountIds = new Guid[1];
            arrAccountIds.SetValue(new Guid("2f096cd8-1683-472c-8e4b-bd2e02653e1e"), 0);
            var dto = new LogiAddGroupMemberDTO
            {
                AccountIds = arrAccountIds
            };

            //Act.
            var response = await ctrl.AddGroupMember(new Guid(GROUP_ID), dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task RemoveGroupMembers_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();
            Guid[] arrAccountIds = new Guid[1];
            arrAccountIds.SetValue(new Guid("2f096cd8-1683-472c-8e4b-bd2e02653e1e"), 0);
            var dto = new LogiModifyGroupOptionsDTO
            {
                AccountIds = arrAccountIds
            };

            //Act.
            var response = await ctrl.RemoveGroupMember(GROUP_ID, dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task UpdateGroup_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();
            var dto = new LogiGroupDataPutDto
            {
                Id = new Guid("c965e35d-c46d-458e-a592-af8b607ee9b2"),
                Description = "Group34 Desc123",
            };
            //Act.
            var response = await ctrl.Put(dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task RemoveMemberFromGroups_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();
            Guid[] groupdIds = new Guid[2];
            groupdIds.SetValue(Guid.NewGuid(), 0);
            groupdIds.SetValue(Guid.NewGuid(), 1);
            var dto = new LogiModifyGroupOptionsDTO
            {
                AccountIds = groupdIds,
                GroupIds = groupdIds
            };

            //Act.
            var response = await ctrl.RemoveMemberFromGroups(Guid.NewGuid().ToString(), dto);

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task DeleteGroup_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();

            //Act.
            var response = await ctrl.DeleteGroup(Guid.NewGuid().ToString());

            // Assert.
            Assert.NotNull(response);

        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task AddGroup_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController();
            var objGrp = new LogiGroupDataPostDTO
            {
                Name = "Test Grp1",
                Description = "Test Description",
            };
            //Act.
            var response = await ctrl.Post(objGrp);

            // Assert.
            Assert.NotNull(response);

        }
        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task AssignRolePrivileges_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController(_logiGroupService);
            _logiGroupService.AssignReportRolePrivileges(Arg.Any<decimal>()).Returns(new LogiAPIResponseDTO<bool>()
            {
                IsSuccess = true,
                Result = true
            });
            //Act.
            var response = await ctrl.AssignReportRolePrivileges();

            // Assert.
            Assert.NotNull(response);
        }

        [Fact(Skip = "Used for testing api only.")]
        [Trait("TestCategory", "IntegrationTest")]
        public async Task SetGroupDatasourcePermissionAsync_Success()
        {
            //Arrange.
            var ctrl = GenerateLogiGroupController(_logiGroupService);
            var sourceId = "90e7d8caf65ed107d1202ck1"; // Dummy string use actual sourceId for sucessful result
            var groupId = Guid.NewGuid().ToString(); // Use actual group id for sucessful result.
            var permission = new List<string>() { "READ" };
            var listOfInputDto = new List<LogiDatasourceDto>
            {
                new LogiDatasourceDto
                {
                    Sid = new LogiSecurityIdentity
                    {
                        Id = groupId,
                        Type = "GROUP"
                    },
                    Permissions = permission
                }
            };
            
            //Act.
            var response = await ctrl.SetGroupDatasourcePermissionAsync(sourceId, listOfInputDto);

            // Assert.
            Assert.NotNull(response);
        }

        private LogiGroupController GenerateLogiGroupController(
           ILogiGroupService logiGroupService = null)
        {
            string sUId = string.Empty;

            var controllerContextGenerator = new ContextGenerator();
            var context = string.IsNullOrEmpty(sUId)
                ? controllerContextGenerator.GenerateEmptyControllerContext()
                : controllerContextGenerator.GenerateControllerContext(sUId);

            var controller =
                new LogiGroupController(logiGroupService ?? LogiGroupService)
                {
                    Request = new System.Net.Http.HttpRequestMessage(),
                    Configuration = new HttpConfiguration()
                };
            controller.Request.Properties.Add("SessionVars", new SessionValues { UserID = 7143439, RoleID = 22 });
            return controller;
        }
    }
}
