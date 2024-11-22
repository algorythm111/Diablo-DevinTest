using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Services.Logi;
using EM.DTO.Logi;
using EM.Entities.Results;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using EM.Tests.Fixtures;
using NSubstitute;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace EM.Tests.LogiServiceTests
{
    [Trait("TestCategory", "UnitTest")]
    public class LogiAccountServiceTest : BaseTest
    {
        private readonly ILogiApiAccountService _logiApiAccountService;
        private readonly ILogiUserRepository _logiUserRepository;
        private readonly ILogiApiSessionService _sessionService;
        private readonly ILogiGroupService _groupService;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private readonly LogiAccountDto _accountDto;
        private const string LoginName = "Varun";
        private const int UserId = 1;
        private const int CompanyId = 123;
        private const int RoleId = 1;
        private const int showParamsOnReports = 0;
        private const int SecurityLevel = 1;
        private static readonly Guid Id = new Guid("a63d43b6-efc2-40c0-bb18-4d443ca8560e");
        private const string SessionId = "123";

        public LogiAccountServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiApiAccountService = Substitute.For<ILogiApiAccountService>();
            _logiUserRepository = Substitute.For<ILogiUserRepository>();
            _sessionService = Substitute.For<ILogiApiSessionService>();
            _groupService = Substitute.For<ILogiGroupService>();
            _companyRepository = Substitute.For<ICompanyRepository>();
            _accountDto = new LogiAccountDto(
                LoginName,
                UserId,
                CompanyId,
                RoleId,
                SecurityLevel,
                "1234"
            );
            SetupMocks();
        }

        private void SetupMocks()
        {
            _logiUserRepository.GetLogiAccountId(UserId).Returns(Id);
            _logiUserRepository.GetNameAndEmailOfUser(UserId).Returns(new LogiUserDetailDTO());
            _logiUserRepository.UpdateLogiUserMapping(Arg.Any<LogiUserMappingDto>(), UserId).Returns(true);
            _companyRepository.GetCompanyById(CompanyId).Returns(new BusinessLogic.Companies.Company());
            _sessionService.GetAdminSession().Returns(SessionId);
            _sessionService.CreateLogOnToken(LoginName).Returns(new LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>
            {
                IsSuccess = true,
                Result = new LogiLogOnTokenResponseDTO { LogOnToken = Id }
            });
            _sessionService.CreateUserSession(Arg.Any<LogOnTokenRequest>()).Returns(new LogiAPIResponseDTO<LogiLogOnResultDataDTO>
            {
                IsSuccess = true,
                Result = new LogiLogOnResultDataDTO { SessionId = SessionId }
            });
            _logiApiAccountService.GetAccountByName(LoginName, SessionId).Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
            {
                IsSuccess = true,
                Result = new LogiAccountDataDTO { Id = Id, Name = LoginName }
            });
            _logiUserRepository.GetLogiGroupIdAndPrivilegeFlag(RoleId, SecurityLevel).Returns(new LogiGroupComposerPrivilegesAddedDto() { GroupId = Id, IsComposerGroupPrivilegesAdded = true });
            _groupService.AssignReportRolePrivileges(Arg.Any<decimal>()).Returns(new LogiAPIResponseDTO<bool>() { IsSuccess = true, Result = true });
            _groupService.GetMemberOf(Arg.Any<LogiMemberOfOptionsDto>()).Returns(new LogiAPIResponseDTO<List<LogiMemberOfDataDto>>
            {
                IsSuccess = true,
                Result = new List<LogiMemberOfDataDto>
                {
                    new LogiMemberOfDataDto
                    {
                        Id = Id,
                        MemberInfo = new LogiGetMemberInfoDto
                        {
                            Name = LoginName,
                            DisplayName = "ROLE_"
                        }
                    }
                }
            });
            _groupService.AddGroupMember(Arg.Any<Guid>(), Arg.Any<LogiAddGroupMemberDTO>()).Returns(new LogiAPIResponseDTO<string>
            {
                IsSuccess = true,
                Result = "Group Members added successfully"
            });
            _groupService.AssignCommonPrivilegesToComposerGroupAsync(Arg.Any<string>()).Returns(new LogiAPIResponseDTO<bool>() { Result = true, IsSuccess = true });
            _groupService.UpdateComposerGroupPrivilegeFlag(Arg.Any<Guid>()).Returns(new SaveResult());
            _logiApiAccountService.UpdateCustomAttribute(Arg.Any<Guid>(), CompanyId, UserId, showParamsOnReports).Returns(true);
            _logiApiAccountService.GetAllProjects().Returns(new LogiAPIResponseDTO<List<LogiProjectDataDto>>
            {
                IsSuccess = true,
                Result = new List<LogiProjectDataDto> { new LogiProjectDataDto() { Id=Guid.NewGuid(),Name="EquityManagement"
                } }
            });
            _logiApiAccountService.SetDefaultProjectToUser(Arg.Any<Guid>(), Arg.Any<Guid>()).Returns(new LogiAPIResponseDTO<bool>() { Result = true, IsSuccess = true });
        }

        [Fact]
        public async Task GetAccountSessionSuccess()
        {
            // Arrange
            var ctrl = CreateRepoInstance(_logiUserRepository, _logiApiAccountService, _sessionService, _groupService, _companyRepository, _logiAPIUserSessionManagement);

            // Act
            var result = await ctrl.AccountSession(_accountDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task AccountSessionTokenSuccess()
        {
            //Arrange
            var ctrl = CreateRepoInstance(_logiUserRepository, _logiApiAccountService, _sessionService, _groupService, _companyRepository, _logiAPIUserSessionManagement);
            _sessionService.GetSessionToken(Arg.Any<LogiSessionTokenOptionsDto>())
               .Returns(new LogiAPIResponseDTO<string>
               {
                   IsSuccess = true,
                   Result = "7687538748"
               });

            // Act
            var result = await ctrl.AccountSessionToken(_accountDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }

        [Fact]
        public async Task DataDiscoveryTokenSuccess()
        {
            //Arrange
            var ctrl = CreateRepoInstance(_logiUserRepository, _logiApiAccountService, _sessionService, _groupService, _companyRepository, _logiAPIUserSessionManagement);
            _sessionService.GetDataDiscoveryToken(Arg.Any<string>())
                .Returns(new LogiAPIResponseDTO<string>
                {
                    IsSuccess = true,
                    Result = "test"
                });
            // Act
            var result = await ctrl.DataDiscoveryToken(_accountDto);

            // Assert
            Assert.NotNull(result);
            Assert.True(result.IsSuccess);
        }
        [Fact]
        public async Task GetDefaultProjectSuccess()
        {
            // Arrange
            var ctrl = CreateRepoInstance(_logiUserRepository, _logiApiAccountService, _sessionService, _groupService, _companyRepository, _logiAPIUserSessionManagement);

            // Act
            var result = await ctrl.GetDefaultProject();

            // Assert
            Assert.NotNull(result);

        }
        private static LogiAccountService CreateRepoInstance(ILogiUserRepository logiUserRepository, ILogiApiAccountService logiAccountService,
           ILogiApiSessionService sessionService, ILogiGroupService groupService, ICompanyRepository companyRepository, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            return new LogiAccountService(logiUserRepository, logiAccountService, sessionService, groupService, companyRepository, logiAPIUserSessionManagement);
        }
    }
}
