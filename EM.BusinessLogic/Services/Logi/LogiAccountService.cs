using ILogi = EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Account.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi
{
    /// <summary>
    /// Manage Logi Account
    /// </summary>
    public class LogiAccountService : ILogi.ILogiAccountService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAccountService>();

        private readonly ILogi.ILogiUserRepository _logiUserRepository;
        private readonly ILogiAccountService _accountService;
        private readonly ILogiSessionService _sessionService;
        public LogiAccountService(
            ILogi.ILogiUserRepository logiUserRepository,
            ILogiAccountService accountService,
            ILogiSessionService sessionService)
        {
            _logiUserRepository = logiUserRepository;
            _accountService = accountService;
            _sessionService = sessionService;
        }

        /// <summary>
        /// Responsible for creating user on logi if not exist and return session
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Session Id with response of LogiAPIResponseDTO</returns>
        [Transaction]
        public async Task<LogiAPIResponseDTO<string>> AccountSession(LogiAccountDto account)
        {
            //Check user exist
            var logiId = await _logiUserRepository.GetLogiAccountId(account.UserId);
            var errorMessage = LogiServices.Common.LogiConstants.EXPECTED_ACCOUNT_CREATION_ERROR;
            
            //If not exist create user and update mapping table
            if (logiId == Guid.Empty)
            {
                var userDetail = _logiUserRepository.GetNameAndEmailOfUser(account.UserId);
                //TODO: Need to check shall we create all users or only those users which have email address and display name
                userDetail.UserId = account.UserId;
                userDetail.Name = account.LoginName;
                userDetail.CompanyId = account.CompanyId;
                var logiUserResponse = await CreateUserInLogi(userDetail);
                if (!logiUserResponse.IsSuccess || logiUserResponse.Result == null)
                {
                    return GetError(errorMessage, new List<string>() { errorMessage });
                }
                _logiUserRepository.UpdateLogiUserMapping(logiUserResponse.Result, account.UserId);
            }

            //Create session
            var session = await CreateSession(account.LoginName, errorMessage);
            return session;
        }

        /// <summary>
        /// Create User in Logi if not exist else fetch existing user
        /// </summary>
        /// <param name="name"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <returns>LogiUserMappingDto with response of LogiAPIResponseDTO</returns>
        private async Task<LogiAPIResponseDTO<LogiUserMappingDto>> CreateUserInLogi(LogiUserDetailDTO userDetail)
        {
            var adminSession = await _sessionService.GetAdminSession();
            if (string.IsNullOrEmpty(adminSession))
            {
                var errorMessage = LogiServices.Common.LogiConstants.EXPECTED_ADMIN_SESSION_ERROR;
                return CommonService.GetError<LogiUserMappingDto>(log, new List<string>() { errorMessage });
            }
            LogiUserMappingDto result = new LogiUserMappingDto()
            {
                CompanyId = userDetail.CompanyId,
                UserId = userDetail.UserId
            };

            //Check user exist in Logi
            var existingLogiUser = (await _accountService.GetAccountByName(userDetail.Name, adminSession));
            if (!existingLogiUser.IsSuccess)
            {
                return CommonService.GetError<LogiUserMappingDto>(log, existingLogiUser.ValidationMessages);
            }
            if (existingLogiUser.Result == null)
            {
                var account = await _accountService.CreateAccount(userDetail, adminSession);
                if (!account.IsSuccess)
                {
                    return CommonService.GetError<LogiUserMappingDto>(log, account.ValidationMessages);
                }
                SetLogiDetails(result, account.Result);
            }
            else
            {
                SetLogiDetails(result, existingLogiUser.Result);
            }
            _logiUserRepository.UpdateLogiUserMapping(result, userDetail.UserId);
            return new LogiAPIResponseDTO<LogiUserMappingDto>() { Result = result, IsSuccess = true };
        }

        /// <summary>
        /// Create LogOn User session
        /// </summary>
        /// <param name="name"></param>
        /// <param name="errorMessage"></param>
        /// <returns>session with response of LogiAPIResponseDTO</returns>
        private async Task<LogiAPIResponseDTO<string>> CreateSession(string name, string errorMessage)
        {
            var logOnTokenResponse = await _sessionService.CreateLogOnToken(name);

            if (!logOnTokenResponse.IsSuccess)
            {
                return GetError(errorMessage, logOnTokenResponse.ValidationMessages);
            }
            var logOnToken = new LogOnTokenRequest { LogOnToken = logOnTokenResponse.Result.LogOnToken.ToString() };
            var session = await _sessionService.CreateUserSession(logOnToken);
            if (!session.IsSuccess || string.IsNullOrEmpty(session.Result.SessionId))
            {
                return GetError(errorMessage, session.ValidationMessages);
            }
            return new LogiAPIResponseDTO<string>() { Result = session.Result.SessionId, IsSuccess = true };
        }

        private void SetLogiDetails(LogiUserMappingDto result, LogiAccountDataDTO accountResult)
        {
            result.LogiAccountId = accountResult.Id;
            result.LogiAccountName = accountResult.Name;
        }
        private LogiAPIResponseDTO<string> GetError(string errorMessage, IList<string> errors)
        {
            var errorResponse = CommonService.GetError<string>(log, errors);
            errorResponse.Result = errorMessage;
            return errorResponse;
        }
    }
}