using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Services.Logi;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.Entities.Results;
using EM.LogiServices.Group.Interfaces;
using EM.Tests.Fixtures;
using FluentAssertions;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using Xunit;
namespace EM.Tests.LogiSymphonyServiceTest
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiGroupServiceTest
    {
        private const int USER_ID = 1;
        private readonly ILogiGroupRepository _logiGroupRepo;
        private readonly ILogiReportService _logiReportService;
        private readonly ILogiApiGroupService _logiApiGroupService;
        private readonly ILogiComposerAPIGroupService _logiComposerAPIGroupService;

        private const string GROUP_ID = "a63d43b6-efc2-40c0-bb18-4d443ca8560e";

        public LogiGroupServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiApiGroupService = Substitute.For<ILogiApiGroupService>();
            _logiGroupRepo = Substitute.For<ILogiGroupRepository>();
            _logiReportService = Substitute.For<ILogiReportService>();
            _logiComposerAPIGroupService = Substitute.For<ILogiComposerAPIGroupService>();
        }

        [Fact]
        public async Task DeleteGroup_ShouldReturnSuccessResponse()
        {
            // Arrange
            string successMsg = "Group deleted successfully";
            _logiApiGroupService.DeleteGroup(GROUP_ID).Returns(new LogiAPIResponseDTO<HttpResponseMessage>()
            {
                IsSuccess = true
            });

            // Act
            var result = await _logiApiGroupService.DeleteGroup(GROUP_ID);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task DeleteGroup_ShouldReturnFailureResponse()
        {
            // Arrange
            _logiApiGroupService.DeleteGroup(GROUP_ID).Returns(new LogiAPIResponseDTO<HttpResponseMessage>()
            {
                IsSuccess = false
            });
            // Act
            var result = await _logiApiGroupService.DeleteGroup(GROUP_ID);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Null(result.Result);
        }

        [Fact]
        public async Task RemoveGroupMembers_ShouldReturnFailureResponse()
        {
            // Arrange
            var dto = new LogiModifyGroupOptionsDTO();
            _logiApiGroupService.RemoveGroupMembers(GROUP_ID, dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false
            });

            // Act
            var result = await _logiApiGroupService.RemoveGroupMembers(GROUP_ID, dto);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
            Assert.Null(result.Result);
        }


        [Fact]
        public async Task RemoveGroupMembers_ShouldReturnSuccessResponse()
        {
            // Arrange
            string successMsg = "Group Members deleted successfully";
            Guid[] arrAccountIds = new Guid[1];
            arrAccountIds.SetValue(Guid.NewGuid(), 0);
            var dto = new LogiModifyGroupOptionsDTO
            {
                AccountIds = arrAccountIds
            };
            _logiApiGroupService.RemoveGroupMembers(GROUP_ID, dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = successMsg
            });

            // Act
            var result = await _logiApiGroupService.RemoveGroupMembers(GROUP_ID, dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(successMsg, result.Result);
        }

        [Fact]
        public async Task AddGroupMember_ShouldReturnSuccessResponse()
        {
            // Arrange
            string successMsg = "Group Members added successfully";
            Guid[] arrAccountIds = new Guid[1];
            arrAccountIds.SetValue(Guid.NewGuid(), 0);
            var dto = new LogiAddGroupMemberDTO
            {
                AccountIds = arrAccountIds
            };
            _logiApiGroupService.AddGroupMember(new Guid(GROUP_ID), dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = successMsg
            });

            // Act
            var result = await _logiApiGroupService.AddGroupMember(new Guid(GROUP_ID), dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(successMsg, result.Result);
        }

        [Fact]
        public async Task UpdateGroup_ShouldReturnSuccessResponse()
        {
            // Arrange
            var dto = new LogiGroupDataPutDto
            {
                Id = Guid.NewGuid(),
                Description = "Test Desc",
            };
            _logiApiGroupService.UpdateGroup(dto).Returns(new LogiAPIResponseDTO<LogiGroupDataPutDto>()
            {
                IsSuccess = true,
                Result = new LogiGroupDataPutDto { Id = Guid.NewGuid(), Name = "Test Name" }
            });

            // Act
            var result = await _logiApiGroupService.UpdateGroup(dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task GetGroupMembers_ShouldReturnSuccessResponse()
        {
            // Arrange
            _logiApiGroupService.GetGroupMembersAsync(GROUP_ID).Returns(new LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>()
            {
                IsSuccess = true,
            });

            // Act
            var result = await _logiApiGroupService.GetGroupMembersAsync(GROUP_ID);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task SyncRoleToGroupAsync_Test()
        {
            //Mock.
            _logiGroupRepo.GetAllActiveStandardRoleAsync()
                .Returns(new List<EmRoleResult>
                {
                    new EmRoleResult
                    {
                        RoleId = 1,
                        RoleName = "Mock_Role"
                    }
                });
            _logiGroupRepo.GetAllLogiGroupAsync()
                .Returns(new List<LogiGroupResult>
                {
                    new LogiGroupResult
                    {
                        RoleId = 2,
                        LogiGroupId = Guid.NewGuid(),
                        GroupName = "Role_Mock_Role"
                    },
                    new LogiGroupResult
                    {
                        RoleId = 2,
                        LogiGroupId = Guid.NewGuid(),
                        GroupName = "Role_Mock_Role_Readonly"
                    }
                });

            _logiApiGroupService.CreateGroup(Arg.Any<LogiGroupDataPostDTO>())
                 .Returns(new LogiAPIResponseDTO<LogiGroupDataPostDTO>
                 {
                     Result = new LogiGroupDataPostDTO
                     {
                         Id = Guid.NewGuid()
                     }
                 });

            _logiApiGroupService.DeleteGroup(Arg.Any<string>())
               .Returns(new LogiAPIResponseDTO<HttpResponseMessage>
               {
                   IsSuccess = true
               });

            _logiGroupRepo.SaveLogiGroupsAsync(Arg.Any<IEnumerable<LogiGroupDbOperation>>(), Arg.Any<int>())
                .Returns(new SaveResult());

            _logiApiGroupService.GetAllGroups().Returns(new LogiAPIResponseDTO<List<LogiGroupDataDto>>
            {
                IsSuccess = false
            });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService);
            var result = await subjectUnderTest.SyncRoleToGroupAsync(USER_ID);

            //Assert.
            result.Successful
                 .Should()
                 .BeTrue();

            result.Errors.Count
                .Should()
                .Be(0);
        }
        [Fact]
        public async Task AssignReportRolePrivileges_ShouldReturnSuccessResponse()
        {
            // Arrange
            _logiReportService.IsReportToRolePrivilegeAllocationSyncedToLogi().Returns(true);
            _logiReportService.AssignReportRolePrivileges(Arg.Any<decimal>()).Returns(new LogiAPIResponseDTO<bool>() { IsSuccess = true, Result = true });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService);
            var result = await subjectUnderTest.AssignReportRolePrivileges(USER_ID);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task AssignReportRolePrivileges_ShouldNotReturnSuccessResponse()
        {
            // Arrange
            _logiReportService.IsReportToRolePrivilegeAllocationSyncedToLogi().Returns(true);
            _logiReportService.AssignReportRolePrivileges(Arg.Any<decimal>()).Returns(new LogiAPIResponseDTO<bool>() { IsSuccess = false, Result = false });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService);
            var result = await subjectUnderTest.AssignReportRolePrivileges(USER_ID);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
        }
        [Fact]
        public async Task SetGroupDatasourcePermissionAsync_ShouldReturnSuccessResponse()
        {
            // Arrange
            var sourceId = "90e7d8caf65ed107d1202ck1"; // Dummy string use actual sourceId for sucessful result
            var groupId = Guid.NewGuid().ToString(); // Use actual group id for sucessful result.
            var permission = new List<string>() { "READ" };
            var dataSourcedtoList = new List<LogiDatasourceDto> { new LogiDatasourceDto
            {
                    Sid = new LogiSecurityIdentity
                    {
                        Id = groupId,
                        Type = "GROUP"
                    },
                    Permissions = permission
                } };
            _logiApiGroupService.SetGroupDatasourcePermissionAsync(Arg.Any<string>(), dataSourcedtoList).Returns(new LogiAPIResponseDTO<HttpResponseMessage>()
            {
                IsSuccess = true
            });
            var listDataSource = new List<LogiDatasourceMappingModel>();
            _logiGroupRepo.AddUpdateDatasourceMapping(listDataSource).Returns(new SaveResult());
            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService);
            var result = await subjectUnderTest.SetGroupDatasourcePermissionAsync(sourceId, dataSourcedtoList, USER_ID, 22);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task SetGroupDatasourcePermissionAsync_ShouldNotReturnSuccessResponse()
        {
            // Arrange
            var sourceId = "90e7d8caf65ed107d1202ck1"; // Dummy string use actual sourceId for sucessful result
            var groupId = Guid.NewGuid().ToString(); // Use actual group id for sucessful result.
            var permission = new List<string>() { "READ" };
            var dataSourcedtoList = new List<LogiDatasourceDto> { new LogiDatasourceDto
            {
                    Sid = new LogiSecurityIdentity
                    {
                        Id = groupId,
                        Type = "GROUP"
                    },
                    Permissions = permission
                } };
            _logiApiGroupService.SetGroupDatasourcePermissionAsync(Arg.Any<string>(), dataSourcedtoList).Returns(new LogiAPIResponseDTO<HttpResponseMessage>()
            {
                IsSuccess = false
            });

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService);
            var result = await subjectUnderTest.SetGroupDatasourcePermissionAsync(sourceId, dataSourcedtoList, USER_ID, 22);

            // Assert
            Assert.NotNull(result);
            Assert.False(result.IsSuccess);
        }

        [Fact]
        public async Task UpdateComposerGroupPrivilegeFlag_ShouldReturnSuccessResponse()
        {
            // Arrange
            var groupId = Guid.NewGuid();
            _logiGroupRepo.UpdateComposerGroupPrivilegeFlag(groupId).Returns(new SaveResult());

            // Act
            var subjectUnderTest = CreateSubjectUnderTest(_logiApiGroupService, _logiGroupRepo, _logiReportService, _logiComposerAPIGroupService);
            var result = await subjectUnderTest.UpdateComposerGroupPrivilegeFlag(groupId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.Successful);
        }

        private static LogiGroupService CreateSubjectUnderTest(ILogiApiGroupService logiApiGroupService = null, ILogiGroupRepository logiGroupRepo = null, ILogiReportService logiReportService = null, ILogiComposerAPIGroupService logiComposerReportService = null)
        {
            return new LogiGroupService(logiApiGroupService, logiGroupRepo, logiReportService, logiComposerReportService);
        }
    }
}
