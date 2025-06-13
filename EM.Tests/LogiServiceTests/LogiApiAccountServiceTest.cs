using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.Entities.Repositories.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Account.Services;
using EM.LogiServices.Common;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Security;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
   
    public class LogiAPIAccountServiceTest : BaseTest
    {
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private readonly LogiUserDetailDTO _userDetail;
        private readonly LogiCustomAttributeDTO _customAttribute;
        private readonly CustomAttributeData _customAttributeData;
        private readonly LogiAccountDataDTO _accountData;
        private readonly List<LogiProjectDataDto> _projects;
        private readonly Dictionary<string, IEnumerable<string>> _headers;
        private readonly string _sessionId = "123";
        private readonly string _url = "https://logidevng.certent.com/managed/";

        private const string LOGI_ACCOUNT_ROUTE = "Account/";
        private const string LOGI_ACCOUNT_NAME_ROUTE = LOGI_ACCOUNT_ROUTE + "Name/";

        public LogiAPIAccountServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiAPICallHelper = Substitute.For<ILogiAPICallHelper>();
            _logiAPIUserSessionManagement = Substitute.For<ILogiAPIUserSessionManagement>();
            _projects = Substitute.For<List<LogiProjectDataDto>>();
            _userDetail = new LogiUserDetailDTO
            {
                CompanyId = 1,
                UserId = 1,
                EmailAddress = "dd@dd.com",
                DisplayName = "User",
                Name = "UserName"
            };
            var logiCustomAttributeValue = new LogiCustomAttributeValue
            {
                Description = "Sample description",
                Id = "12345",
                IsBuiltIn = false,
                IsMultiValue = true,
                IsSecure = false,
                Name = "UserId",
                TenantId = "Tenant123"
            };
            _customAttribute = new LogiCustomAttributeDTO { Key = "user1", Value = logiCustomAttributeValue };
            _customAttributeData = new CustomAttributeData
            {
                Key = _customAttribute.Key,
                Value = new Value
                {
                    AttributeId = _customAttribute.Key,
                    SingleValue = "test",
                    Values = new List<string> { "134" }
                }
            };
            var customAttributesList = new List<CustomAttributeData> { _customAttributeData };
            var customAttributeDTO = new List<LogiCustomAttributeDTO> { _customAttribute };

            _accountData = new LogiAccountDataDTO
            {
                Name = _userDetail.Name,
                Id = Guid.NewGuid(),
                AccountType = LogiConstants.DEFAULT_ACCOUNT_TYPE,
                SeatKind = LogiSeatKindDTO.PowerUser,
                Password = Membership.GeneratePassword(25, 10),
                DisplayName = _userDetail.DisplayName,
                EmailAddress = _userDetail.EmailAddress,
                CustomAttributes = customAttributesList
            };
            _headers = new Dictionary<string, IEnumerable<string>>
            {
                { "Content-Type", new List<string> { "application/json" } },
                { "Accept", new List<string> { "application/xml" } }
            };
        }
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task CreateAccountSuccess()
        {
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);

            _logiAPICallHelper.GetAuthHeader(_sessionId).Returns(_headers);
            _logiAPICallHelper.GetAsync<List<LogiCustomAttributeDTO>>(LogiConstants.LOGI_CUSTOM_ATTRIBUTE_ROUTE, _headers)
                .Returns(new LogiAPIResponseDTO<List<LogiCustomAttributeDTO>>
                {
                    IsSuccess = true,
                    Result = new List<LogiCustomAttributeDTO> { _customAttribute }
                });

            _logiAPICallHelper.GetAppBaseUrl().Returns(_url);
            _logiAPICallHelper.PostAsync<LogiAccountDataDTO, LogiAccountDataDTO>(
                Arg.Any<LogiAccountDataDTO>(),
                LOGI_ACCOUNT_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
                {
                    IsSuccess = true,
                    Result = _accountData
                });

            // Act
            var result = await svc.CreateAccount(_userDetail, _sessionId);

            // Assert
            Assert.True(result.IsSuccess);
        }
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetAccountByNameSuccess()
        {
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);
            _logiAPICallHelper.GetAuthHeader(_sessionId).Returns(_headers);
            _logiAPICallHelper.GetAppBaseUrl().Returns(_url);
            _logiAPICallHelper.PostAsync<string, LogiAccountDataDTO>(
                Arg.Any<string>(),
                LOGI_ACCOUNT_NAME_ROUTE,
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
               .Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
               {
                   IsSuccess = true,
                   Result = _accountData
               });

            // Act
            var result = await svc.GetAccountByName(_userDetail.Name, _sessionId);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(_accountData, result.Result);
        }

        #region Logi Composer related Test Cases
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetLogiComposerByName_Success()
        {
            // Arrange
            var customAttribute = new ComposerByName
            {
                Content = new List<LogiComposerGetByNameDto>
                {
                    new LogiComposerGetByNameDto
                    {
                        Id = "89gl156bf65ed107d1202asd",
                        Name = "Test"
                    }
                }
            };
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);
            _logiAPICallHelper.GetAuthHeader(_sessionId).Returns(_headers);
            _logiAPICallHelper.GetAsync<string>(Arg.Any<string>(), _headers).Returns(new LogiAPIResponseDTO<string> { IsSuccess = true, Result = _sessionId });
            _logiAPICallHelper.GetAsync<ComposerByName>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>(), LogiServiceTypeEnum.Composer).Returns(new LogiAPIResponseDTO<ComposerByName> { IsSuccess = true, Result = customAttribute });

            // Act
            var res = await svc.GetLogiComposerByName("Test", _sessionId);

            // Assert
            Assert.NotNull(res);
            Assert.True(res.IsSuccess);
        }
        #endregion

        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task GetAllProjectsSuccess()
        {
            //Arrange
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);
            _logiAPIUserSessionManagement.GetAdminSessionIdAsync().Returns(_sessionId);
            _logiAPICallHelper.GetAsync<List<LogiProjectDataDto>>(Arg.Any<string>(), Arg.Any<Dictionary<string, IEnumerable<string>>>())
               .Returns(new LogiAPIResponseDTO<List<LogiProjectDataDto>>
               {
                   IsSuccess = true,
                   Result = _projects
               });

            // Act
            var result = await svc.GetAllProjects();

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
            Assert.Equal(_projects, result.Result);
        }
        [Trait("TestCategory", "UnitTest")]
        [Fact]
        public async Task SetDefaultProjectToUserSuccess()
        {
            //Arrange
            var svc = CreateServiceInstance(_logiAPICallHelper, _logiAPIUserSessionManagement);
            _logiAPIUserSessionManagement.GetAdminSessionIdAsync().Returns(_sessionId);
            _logiAPICallHelper.PostAsync<LogiWriteUserDataOptionsDto, bool>(
                Arg.Any<LogiWriteUserDataOptionsDto>(), Arg.Any<string>(),
                Arg.Any<Dictionary<string, IEnumerable<string>>>())
                .Returns(new LogiAPIResponseDTO<bool>
                {
                    IsSuccess = true,
                    Result = true
                });

            // Act
            var result = await svc.SetDefaultProjectToUser(Guid.NewGuid(), Guid.NewGuid());

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        private static LogiApiAccountService CreateServiceInstance(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            return new LogiApiAccountService(logiAPICallHelper, logiAPIUserSessionManagement);
        }
    }
}
