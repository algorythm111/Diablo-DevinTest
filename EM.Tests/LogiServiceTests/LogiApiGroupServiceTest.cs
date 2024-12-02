using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using EM.LogiServices.Group.Services;
using Xunit;
using EM.Tests.Fixtures;
using System.Net.Http;
using System.Linq;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiApiGroupServiceTest : BaseTest
    {
        private readonly ILogiApiGroupService _logiApiGroupService;
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private const string LOGI_GROUP_ROUTE = "Group/";
        private const string LOGI_ADD_GROUPMEMBERS = "Group/AddMembers/";
        private const string LOGI_REMOVE_GROUPMEMBERS = "Group/RemoveMembers/";
        private const string LOGI_FETCH_GROUPMEMBERS = "Group/GetMembers/";
        private const string LOGI_REMOVE_MEMBER_FROM_GROUPS = "Group/RemoveMemberFromGroups/";
        private const string LOGI_GET_GROUP_FROM_GROUP_NAME = "Group/Query/";
        private const string Name = "Test";
        private (string, string) AdminCreds = ("test", "pwd");
        private const string Id = "a63d43b6-efc2-40c0-bb18-4d443ca8560e";
        private const string ExpectedSessionId = "123225";

        // Class-level header dictionary
        private Dictionary<string, IEnumerable<string>> _headers;

        public LogiApiGroupServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();

            // Initialize the header dictionary
            _headers = new Dictionary<string, IEnumerable<string>>
            {
                { "Content-Type", new List<string> { "application/json" } },
                { "Accept", new List<string> { "application/xml" } }
            };
        }

        private static LogiApiGroupService CreateServiceInstance(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            return new LogiApiGroupService(logiAPICallHelper, logiAPIUserSessionManagement);
        }

        private void SetupCommonMocks()
        {
            _logiAPIUserSessionManagement.GetAdminSessionIdAsync().Returns(ExpectedSessionId);
            _logiAPICallHelper.GetAuthHeader(ExpectedSessionId).Returns(_headers);
        }

        [Fact]
        public async Task CreateGroupSuccess()
        {
            // Arrange
            var logiGroupData = new LogiGroupDataPostDTO
            {
                Name = "GroupName",
                CultureName = "test",
                DisplayName = "GroupName"
            };

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(
                Arg.Any<LogiGroupDataPostDTO>(),
                LOGI_GROUP_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiGroupDataPostDTO>
                {
                    IsSuccess = true,
                    Result = logiGroupData
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.CreateGroup(logiGroupData);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task CreateGroupFail()
        {
            // Arrange
            var logiGroupData = new LogiGroupDataPostDTO
            {
                Name = "GroupName",
                CultureName = "test",
                DisplayName = "GroupName"
            };

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(
                Arg.Any<LogiGroupDataPostDTO>(),
                LOGI_GROUP_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiGroupDataPostDTO>
                {
                    IsSuccess = false,
                    Result = new LogiGroupDataPostDTO { }
                });
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.CreateGroup(logiGroupData);

            // Assert
            Assert.NotNull(result);
            Assert.True(!result.IsSuccess);
        }


        [Fact]
        public async Task AddGroupMemberSuccess()
        {
            // Arrange
            var ExpectedResult = "Group Members added successfully";
            Guid AddgroupId = new Guid(Id);
            var logAddGroupMemberDTO = new LogiAddGroupMemberDTO
            {
                AccountIds = new Guid[1]
            };

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, LogiGroupMemberResponseDTO>(
                Arg.Any<LogiAddGroupMemberDTO>(),
                LOGI_ADD_GROUPMEMBERS + $"/{AddgroupId}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiGroupMemberResponseDTO>
                {
                    IsSuccess = true,
                    Result = new LogiGroupMemberResponseDTO() { Success = true }
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.AddGroupMember(AddgroupId, logAddGroupMemberDTO);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(ExpectedResult, result.Result);
        }

        [Fact]
        public async Task AddGroupMemberFail()
        {
            // Arrange
            var ExpectedResult = "Group Members added successfully";
            Guid AddgroupId = new Guid(Id);
            var logAddGroupMemberDTO = new LogiAddGroupMemberDTO
            {
                AccountIds = new Guid[1]
            };

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, LogiGroupMemberResponseDTO>(
                Arg.Any<LogiAddGroupMemberDTO>(),
                LOGI_ADD_GROUPMEMBERS + $"/{AddgroupId}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiGroupMemberResponseDTO>
                {
                    IsSuccess = false,
                    Result = new LogiGroupMemberResponseDTO() { Success = false }
                });
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.AddGroupMember(AddgroupId, logAddGroupMemberDTO);

            // Assert
            Assert.NotNull(result);
            Assert.True(!result.IsSuccess);
            Assert.NotEqual(ExpectedResult, result.Result);
        }

        [Fact]
        public async Task DeleteGroupSuccess()
        {
            // Arrange
            SetupCommonMocks();

            _logiAPICallHelper.DeleteAsync<HttpResponseMessage>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<HttpResponseMessage>
                {
                    IsSuccess = true,
                    Result = new HttpResponseMessage() { ReasonPhrase = "OK" }
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.DeleteGroup(Id);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task DeleteGroupFail()
        {
            // Arrange
            SetupCommonMocks();

            _logiAPICallHelper.DeleteAsync<HttpResponseMessage>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<HttpResponseMessage>
                {
                    IsSuccess = false,
                    Result = new HttpResponseMessage() { ReasonPhrase = "Bad Request" }
                });
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.DeleteGroup(Id);

            // Assert
            Assert.NotNull(result);
            Assert.True(!result.IsSuccess);
        }

        [Fact]
        public async Task RemoveGroupMembersSuccess()
        {
            // Arrange
            var logiGroupMember = new LogiModifyGroupOptionsDTO
            {
                AccountIds = new Guid[1]
            };
            var ExpectedResult = "Group Members deleted successfully";
            Guid AddgroupId = new Guid(Id);

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, string>(
                Arg.Any<LogiModifyGroupOptionsDTO>(),
                LOGI_REMOVE_GROUPMEMBERS + $"/{AddgroupId}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<string>
                {
                    IsSuccess = true,
                    Result = "Group Members deleted successfully"
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.RemoveGroupMembers(Id, logiGroupMember);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(ExpectedResult, result.Result);
        }
        [Fact]
        public async Task RemoveGroupMembersFail()
        {
            // Arrange
            var logiGroupMember = new LogiModifyGroupOptionsDTO
            {
                AccountIds = new Guid[1]
            };
            var ExpectedResult = "Group Members deleted successfully";
            Guid AddgroupId = new Guid(Id);

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, string>(
                Arg.Any<LogiModifyGroupOptionsDTO>(),
                LOGI_REMOVE_GROUPMEMBERS + $"/{AddgroupId}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<string>
                {
                    IsSuccess = false,
                    Result = ""
                });
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.RemoveGroupMembers(Id, logiGroupMember);

            // Assert
            Assert.NotNull(result);
            Assert.True(!result.IsSuccess);
            Assert.NotEqual(ExpectedResult, result.Result);
        }

        [Fact]
        public async Task GetGroupMembersAsync()
        {
            // Arrange
            Guid groupId = new Guid(Id);
            var groupMember = new LogiGetMemberInfoDto
            {
                DisplayName = Name,
                Id = groupId,
                Name = "test"
            };
            var groupMembers = new List<LogiGetMemberInfoDto> { groupMember };
            var logiGroupMembers = new List<List<LogiGetMemberInfoDto>> { groupMembers };

            SetupCommonMocks();

            _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(
                LOGI_FETCH_GROUPMEMBERS + $"/{groupId}/", Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>
                {
                    IsSuccess = true,
                    Result = logiGroupMembers
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.GetGroupMembersAsync(Id);

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task GetGroupMembersFail()
        {
            // Arrange
            Guid groupId = new Guid(Id);
            var groupMember = new LogiGetMemberInfoDto
            {
                DisplayName = Name,
                Id = groupId,
                Name = "test"
            };
            var groupMembers = new List<LogiGetMemberInfoDto> { groupMember };
            var logiGroupMembers = new List<List<LogiGetMemberInfoDto>> { groupMembers };

            SetupCommonMocks();

            _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(
                LOGI_FETCH_GROUPMEMBERS + $"/{groupId}/", Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>
                {
                    IsSuccess = false,
                    Result = new List<List<LogiGetMemberInfoDto>>()
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.GetGroupMembersAsync(Id);

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(!result.IsSuccess);
        }

        [Fact]
        public async Task UpdateGroupSuccess()
        {
            // Arrange
            Guid groupId = new Guid(Id);
            var groupData = new LogiGroupDataPutDto
            {
                Id = groupId,
                Name = Name,
                DisplayName = AdminCreds.Item1
            };

            SetupCommonMocks();

            _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(
                Arg.Any<LogiGroupDataPutDto>(), LOGI_GROUP_ROUTE + $"/{groupData.Id}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(new LogiAPIResponseDTO<LogiGroupDataPutDto>
                {
                    IsSuccess = true,
                    Result = groupData
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.UpdateGroup(groupData);

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task UpdateGroupFail()
        {
            // Arrange
            Guid groupId = new Guid(Id);
            var groupData = new LogiGroupDataPutDto
            {
                Id = groupId,
                Name = Name,
                DisplayName = AdminCreds.Item1
            };

            SetupCommonMocks();

            _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(
                Arg.Any<LogiGroupDataPutDto>(), LOGI_GROUP_ROUTE + $"/{groupData.Id}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(new LogiAPIResponseDTO<LogiGroupDataPutDto>
                {
                    IsSuccess = true,
                    Result = new LogiGroupDataPutDto()
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.UpdateGroup(groupData);

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task RemoveMemberFromGroupsSuccess()
        {
            // Arrange
            var groupDetails = new LogiModifyGroupOptionsDTO
            {
                AccountIds = new Guid[1]
            };
            var expectedResult = "Member deleted successfully from all the given groups";

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, LogiGroupMemberResponseDTO>(
                Arg.Any<LogiModifyGroupOptionsDTO>(),
                LOGI_REMOVE_MEMBER_FROM_GROUPS + $"/{Id}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(new LogiAPIResponseDTO<LogiGroupMemberResponseDTO>
                {
                    IsSuccess = true,
                    Result = new LogiGroupMemberResponseDTO() { Success = true }
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.RemoveMemberFromGroups(Id, groupDetails);

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(result.IsSuccess);
            Assert.Equal(expectedResult, result.Result);
        }
        [Fact]
        public async Task RemoveMemberFromGroupsFail()
        {
            // Arrange
            var groupDetails = new LogiModifyGroupOptionsDTO
            {
                AccountIds = new Guid[1]
            };
            var expectedResult = "Member deleted successfully from all the given groups";

            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, LogiGroupMemberResponseDTO>(
                Arg.Any<LogiModifyGroupOptionsDTO>(),
                LOGI_REMOVE_MEMBER_FROM_GROUPS + $"/{Id}/",
                Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(new LogiAPIResponseDTO<LogiGroupMemberResponseDTO>
                {
                    IsSuccess = false,
                    Result = new LogiGroupMemberResponseDTO() { Success = false }
                });
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.RemoveMemberFromGroups(Id, groupDetails);

            // Assert
            Assert.True(!result.IsSuccess);
            Assert.NotEqual(expectedResult, result.Result);
        }

        [Fact]
        public async Task GetGroupByGroupNameSuccess()
        {
            // Arrange
            SetupCommonMocks();

            _logiAPICallHelper.PostAsync<LogiGetGroupsOptionsDto, List<LogiGroupDataDto>>(
                Arg.Any<LogiGetGroupsOptionsDto>(),
                LOGI_GET_GROUP_FROM_GROUP_NAME,
                Arg.Any<Dictionary<string, IEnumerable<string>>>()).Returns(new LogiAPIResponseDTO<List<LogiGroupDataDto>>
                {
                    IsSuccess = true,
                    Result = new List<LogiGroupDataDto> { }
                });
            _logiAPIUserSessionManagement.GenerateHeaderWithAdminToken().Returns(new Dictionary<string, IEnumerable<string>>());
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            // Act 
            var result = await svc.GetAllGroups();

            // Assert
            Assert.NotNull(result.Result);
            Assert.True(result.IsSuccess);
        }
    }
}
