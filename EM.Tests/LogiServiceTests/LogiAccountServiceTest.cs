using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Services.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Group.Interfaces;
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
        private readonly ILogiApiGroupService _groupService;
        private const string LoginName = "Varun";
        private const int UserId = 1;
        private const int CompanyId = 123;
        private const int RoleId = 1;
        private const int SecurityLevel = 1;
        private const string Id = "a63d43b6-efc2-40c0-bb18-4d443ca8560e";
        private const string SessionId = "123";

        public LogiAccountServiceTest()
        {
            AutomapperFixture.Initialize();
            _logiApiAccountService = Substitute.For<ILogiApiAccountService>();
            _logiUserRepository = Substitute.For<ILogiUserRepository>();
            _sessionService = Substitute.For<ILogiApiSessionService>();
            _groupService = Substitute.For<ILogiApiGroupService>();
        }
        [Fact]
        public async Task GetAccountSessionSuccess()
        {
            var accountData = new LogiAccountDto(
                     LoginName,
                     UserId,
                     CompanyId,
                     RoleId,
                     SecurityLevel,
                     "1234"
                    );
            var logiGetMemberInfoDto = new LogiGetMemberInfoDto
            {
                Name = LoginName,
                DisplayName = "ROLE_"
            };
            var ctrl = CreateRepoInstance(_logiUserRepository, _logiApiAccountService, _sessionService, _groupService);

            _logiUserRepository.GetLogiAccountId(UserId)
                .Returns(new Guid());
            _logiUserRepository.GetNameAndEmailOfUser(UserId)
                .Returns(new LogiUserDetailDTO());
            _logiUserRepository.UpdateLogiUserMapping(Arg.Any<LogiUserMappingDto>(), UserId)
                .Returns(true);
            _sessionService.GetAdminSession().Returns(SessionId);
            _logiApiAccountService.GetAccountByName(accountData.LoginName, SessionId)
               .Returns(new LogiAPIResponseDTO<LogiAccountDataDTO>
               {
                   IsSuccess = true,
                   Result = new LogiAccountDataDTO { Id = new Guid(), Name = LoginName }
               });
            _sessionService.CreateLogOnToken(LoginName)
                .Returns(new LogiAPIResponseDTO<LogiLogOnTokenResponseDTO>
                {
                    IsSuccess = true,
                    Result = new LogiLogOnTokenResponseDTO { LogOnToken = new Guid(Id) }
                });
            _sessionService.CreateUserSession(Arg.Any<LogOnTokenRequest>())
                .Returns(new LogiAPIResponseDTO<LogiLogOnResultDataDTO>
                {
                    IsSuccess = true,
                    Result = new LogiLogOnResultDataDTO { SessionId = SessionId }
                });
            _groupService.GetMemberOf(Arg.Any<LogiMemberOfOptionsDto>())
                .Returns(new LogiAPIResponseDTO<List<LogiMemberOfDataDto>>()
                {
                    IsSuccess = true,
                    Result = new List<LogiMemberOfDataDto> { new LogiMemberOfDataDto {
                        Id = new Guid(Id),
                        MemberInfo= logiGetMemberInfoDto
                    }}
                });
            _logiUserRepository.GetLogiGroupId(RoleId, SecurityLevel)
                .Returns(new Guid(Id));
            _groupService.AddGroupMember(Arg.Any<Guid>(), Arg.Any<LogiAddGroupMemberDTO>())
                .Returns(new LogiAPIResponseDTO<string>()
                {
                    IsSuccess = true,
                    Result = "Group Members added successfully"
                });
            _logiApiAccountService.UpdateCustomAttribute(Arg.Any<Guid>(), CompanyId).Returns(true);

            //Act
            var result = ctrl.AccountSession(accountData);

            //Assert
            Assert.NotNull(result);
            Assert.True(result.Result.IsSuccess);
        }

        private static LogiAccountService CreateRepoInstance(ILogiUserRepository logiUserRepository, ILogiApiAccountService logiAccountService,
           ILogiApiSessionService _sessionService, ILogiApiGroupService _groupService)
        {
            return new LogiAccountService(logiUserRepository, logiAccountService, _sessionService, _groupService);

        }
    }
}
