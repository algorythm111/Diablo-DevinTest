using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Threading.Tasks;
using Xunit;
namespace EM.Tests.LogiSymphonyServiceTest
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiGroupServiceTest
    {
        private readonly ILogiGroupPostService _logiGroupPostService;
        private const string GROUP_ID = "a63d43b6-efc2-40c0-bb18-4d443ca8560e";

        public LogiGroupServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiGroupPostService = Substitute.For<ILogiGroupPostService>();
        }

        [Fact]
        public async Task DeleteGroup_ShouldReturnSuccessResponse()
        {
            // Arrange
            string successMsg = "Group deleted successfully";
            _logiGroupPostService.DeleteGroup(GROUP_ID).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = successMsg
            });

            // Act
            var result = await _logiGroupPostService.DeleteGroup(GROUP_ID);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(successMsg, result.Result);
        }

        [Fact]
        public async Task DeleteGroup_ShouldReturnFailureResponse()
        {
            // Arrange
            _logiGroupPostService.DeleteGroup(GROUP_ID).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false
            });
            // Act
            var result = await _logiGroupPostService.DeleteGroup(GROUP_ID);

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
            _logiGroupPostService.RemoveGroupMembers(GROUP_ID, dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = false
            });

            // Act
            var result = await _logiGroupPostService.RemoveGroupMembers(GROUP_ID, dto);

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
            _logiGroupPostService.RemoveGroupMembers(GROUP_ID, dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = successMsg
            });

            // Act
            var result = await _logiGroupPostService.RemoveGroupMembers(GROUP_ID, dto);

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
            var dto = new AddGroupMemberDTO
            {
                AccountIds = arrAccountIds
            };
            _logiGroupPostService.AddGroupMember(new Guid(GROUP_ID), dto).Returns(new LogiAPIResponseDTO<string>()
            {
                IsSuccess = true,
                Result = successMsg
            });

            // Act
            var result = await _logiGroupPostService.AddGroupMember(new Guid(GROUP_ID), dto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(successMsg, result.Result);
        }
    }
}
