using EM.BusinessLogic.Interfaces;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Logi;
using EM.DTO.LOGI;
using EM.LogiServices.Account.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.Services.Services
{
    /// <summary>
    /// Manage Logi Account
    /// </summary>
    public class LogiAccountService : ILogiAccountService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAccountService>();

        private readonly IUserRepository _userRepository;
        private readonly IAccountService _accountService;
        private readonly ISessionService _sessionService;

        public LogiAccountService(
            IUserRepository userRepository,
            IAccountService accountService,
            ISessionService sessionService)
        {
            _userRepository = userRepository;
            _accountService = accountService;
            _sessionService = sessionService;
        }

        [Transaction]
        public async Task<LogiAPIResponseDTO<string>> LogiAccountSession(string loginName, int userId, int companyId, int roleId, int securityLevel)
        {
            //Check user exist
            var logiId = await _userRepository.CheckLogiUserMapping(userId);
            var name = GenerateUserLogiName(loginName, userId);
            var errorMessage = "Account Creation Failed.";
            //If not exist create user and update mapping table
            if (logiId == Guid.Empty)
            {
                var logiUserResponse = await CreateUserInLogi(name, userId, companyId);
                if (!logiUserResponse.IsSuccess || logiUserResponse.Result == null)
                {
                    return GetError(errorMessage, logiUserResponse.ValidationMessages);
                }
                _userRepository.UpdateLogiUserMapping(logiUserResponse.Result, userId);
            }

            //Create session
            var session = await CreateSession(name, errorMessage);
            return session;
        }

        private async Task<LogiAPIResponseDTO<LogiUserMappingDto>> CreateUserInLogi(string name, int userId, int companyId)
        {
            var adminSession = await _sessionService.GetAdminSession();
            if (string.IsNullOrEmpty(adminSession))
            {
                var errorMessage = "Error in Admin session on Logi Symphony";
                return GetError([errorMessage]);

            }
            LogiUserMappingDto result = new()
            {
                CompanyId = companyId,
                UserId = userId
            };

            //Check user exist in Logi
            var existingLogiUser = (await _accountService.GetAccountByName(name, adminSession));
            if (!existingLogiUser.IsSuccess)
            {
                return GetError(existingLogiUser.ValidationMessages);
            }
            if (existingLogiUser.Result == null)
            {
                var account = await _accountService.CreateAccount(name, userId, companyId, adminSession);
                if (!account.IsSuccess)
                {
                    return GetError(account.ValidationMessages);
                }
                var accountResult = account.Result;
                result.LogiAccountId = accountResult.Id;
                result.LogiAccountName = accountResult.Name;
            }
            else
            {
                result.LogiAccountId = existingLogiUser.Result.Id;
                result.LogiAccountName = existingLogiUser.Result.Name;
            }
            _userRepository.UpdateLogiUserMapping(result, userId);
            return new LogiAPIResponseDTO<LogiUserMappingDto>() { Result = result, IsSuccess = true };
        }

        private LogiAPIResponseDTO<LogiUserMappingDto> GetError(IList<string> errors)
        {
            log.Error(string.Join(" ", errors));
            return new LogiAPIResponseDTO<LogiUserMappingDto>() { ValidationMessages = errors, IsSuccess = false };
        }

        private async Task<LogiAPIResponseDTO<string>> CreateSession(string name, string logOnTokenError)
        {
            var logOnTokenResponse = await _sessionService.CreateLogOnToken(name);

            if (!logOnTokenResponse.IsSuccess)
            {
                return GetError(logOnTokenError, logOnTokenResponse.ValidationMessages);

            }
            var logOnToken = new LogOnTokenRequest { LogOnToken = logOnTokenResponse.Result.LogOnToken.ToString() };
            var session = await _sessionService.CreateUserSession(logOnToken);
            if (!session.IsSuccess || string.IsNullOrEmpty(session.Result.SessionId))
            {
                return GetError(logOnTokenError, session.ValidationMessages);
            }
            return new LogiAPIResponseDTO<string>() { Result = session.Result.SessionId, IsSuccess = true };
        }

        private LogiAPIResponseDTO<string> GetError(string logOnTokenError, IList<string> errors)
        {
            log.Error(string.Join(" ", errors));
            return new LogiAPIResponseDTO<string>() { Result = logOnTokenError, ValidationMessages = errors, IsSuccess = false };
        }
        private string GenerateUserLogiName(string loginName, int userId)
        {
            //Sample Format of name will be loginId.U1234
            return $"{loginName.ToLower()}.U{userId}";
        }
    }
}