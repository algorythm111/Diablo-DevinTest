using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.DTO.Logi;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using Datadog.Trace.Annotations;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Linq;
using System.Threading.Tasks;
using ILogi = EM.BusinessLogic.Interfaces.Logi;

namespace EM.BusinessLogic.Services.Logi
{
    /// <summary>
    /// Manage Logi Account
    /// </summary>
    public class LogiAccountService : ILogi.ILogiAccountService
    {
        private static readonly Serilog.ILogger log = Serilog.Log.ForContext<LogiAccountService>();

        private readonly ILogi.ILogiUserRepository _logiUserRepository;
        private readonly ILogiApiAccountService _accountService;
        private readonly ILogiApiSessionService _sessionService;
        private readonly ILogiGroupService _groupService;
        private readonly ICompanyRepository _companyRepository;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;
        private const string CREATE_ACCOUNT_MESSAGE = "Creating account in Logi Symphony";
        private const string UPDATE_USER_MAPPING_MESSAGE = "Update account in EM database";
        private const string CREATE_LOGI_LOGIN_TOKEN_MESSAGE = "Logging to Logi Symphony...";
        private const string CREATE_LOGI_USER_SESSION_MESSAGE = "Create Logi Symphony user session.";
        private const string DEFAULT_PROJECT_SETUP_ERROR_MESSAGE = "Default Project not setup for this user.";
        private const string COMPOSER_PRIVILEGE_FLAG_ERROR_MESSAGE = "Composer Group Privilege flag not updated for {0}";
        private const string ROLE_GROUP_NAME_INITIAL = "Role_";
        public LogiAccountService(
            ILogiUserRepository logiUserRepository,
            ILogiApiAccountService accountService,
            ILogiApiSessionService sessionService,
            ILogiGroupService groupService,
            ICompanyRepository companyRepository,
            ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            _logiUserRepository = logiUserRepository;
            _accountService = accountService;
            _sessionService = sessionService;
            _groupService = groupService;
            _companyRepository = companyRepository;
            _logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        /// <summary>
        /// Responsible for creating user on logi if not exist and return session
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Session Id with response of LogiAPIResponseDTO</returns>
        [Trace]
        public async Task<LogiAPIResponseDTO<string>> AccountSession(LogiAccountDto account)
        {
            //Check user exist
            var logiId = await _logiUserRepository.GetLogiAccountId(account.UserId);
            var errorMessage = LogiConstants.EXPECTED_ACCOUNT_CREATION_ERROR;
            var showParametersOnReports = _companyRepository.GetCompanyById(account.CompanyId).ShowParametersOnReports ? 1 : 0;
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
                logiId = logiUserResponse.Result.DundasUserId;
                var isLogiUserMappingUpdated = _logiUserRepository.UpdateLogiUserMapping(logiUserResponse.Result, account.UserId);
                if (!isLogiUserMappingUpdated)
                {
                    return GetError(errorMessage, new List<string>() { errorMessage });
                }
            }
            //User Role Group Management
            var isRoleGroupProcessCompleted = await UserRoleGroupManagement(logiId, account);
            if (!isRoleGroupProcessCompleted)
            {
                return GetError(errorMessage, new List<string>() { errorMessage });
            }

            //User Attribute Management
            var isAttibuteManagementProcessCompleted = await UserAttibuteManagement(logiId, account, showParametersOnReports);
            if (!isAttibuteManagementProcessCompleted)
            {
                return GetError(errorMessage, new List<string>() { errorMessage });
            }
            //Create session
            var session = await CreateSession(account.LoginName, errorMessage);
            return session;
        }

        /// <summary>
        /// Responsible for creating user on logi if not exist and return session Token
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Session Token with response of LogiAPIResponseDTO</returns>
        [Trace]
        public async Task<LogiAPIResponseDTO<IDictionary<string, string>>> AccountSessionToken(LogiAccountDto account, string logiSessionId = null)
        {
            var result = new LogiAPIResponseDTO<IDictionary<string, string>>();
            var sessionAndSessionToken = new Dictionary<string, string>();
            var errorAccountCreationMessage = LogiConstants.EXPECTED_ACCOUNT_CREATION_ERROR;
            var errorSessionTokenMessage = LogiConstants.EXPECTED_TOKEN_ERROR;
            string sessionId = logiSessionId;
            var isLogiSessionIDValid = new LogiAPIResponseDTO<bool>();
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                isLogiSessionIDValid = await _logiAPIUserSessionManagement.IsValidSessionAsync(sessionId);
            }
            if (string.IsNullOrWhiteSpace(sessionId) || !isLogiSessionIDValid.Result)
            {
                var session = await AccountSession(account);
                if (!session.IsSuccess)
                    return GetError<IDictionary<string, string>>(log, new List<string>() { errorAccountCreationMessage });
                sessionAndSessionToken.Add(LogiConstants.LOGISESSIONID, session.Result);
                sessionId = session.Result;
            }

            // update the token expiration to 1 day 
            var tokenLifetime = new TimeSpan(1, 0, 0, 0);
            var sessionTokenOption = new LogiSessionTokenOptionsDto() { SessionId = sessionId, TokenLifetime = tokenLifetime };
            var sessionToken = await _sessionService.GetSessionToken(sessionTokenOption);
            if (!sessionToken.IsSuccess)
                return GetError<IDictionary<string, string>>(log, new List<string>() { errorSessionTokenMessage });
            sessionAndSessionToken.Add(LogiConstants.LOGISESSIONTOKEN, sessionToken.Result);
            result.Result = sessionAndSessionToken;
            result.IsSuccess = true;
            return result;
        }

        /// <summary>
        /// Responsible for creating user on logi if not exist and return data discovery Token
        /// </summary>
        /// <param name="account"></param>
        /// <returns>Data Discovey Token with response of LogiAPIResponseDTO</returns>
        [Trace]
        public async Task<LogiAPIResponseDTO<IDictionary<string, string>>> DataDiscoveryToken(LogiAccountDto account, string dataDiscoverySessionId = null)
        {
            var result = new LogiAPIResponseDTO<IDictionary<string, string>>();
            var sessionAndSessionToken = new Dictionary<string, string>();
            string sessionId = dataDiscoverySessionId;
            var isDataDiscoverySessionIDValid = new LogiAPIResponseDTO<bool>();
            if (!string.IsNullOrWhiteSpace(sessionId))
            {
                isDataDiscoverySessionIDValid = await _logiAPIUserSessionManagement.IsValidSessionAsync(sessionId);
            }
            var errorAccountCreationMessage = LogiConstants.EXPECTED_ACCOUNT_CREATION_ERROR;
            var errorTokenMessage = LogiConstants.EXPECTED_TOKEN_ERROR;
            if (string.IsNullOrWhiteSpace(sessionId) || !isDataDiscoverySessionIDValid.Result)
            {
                var session = await AccountSession(account);
                if (!session.IsSuccess)
                    return GetError<IDictionary<string, string>>(log, new List<string>() { errorAccountCreationMessage });
                sessionAndSessionToken.Add(LogiConstants.DATADISCOVERYSESSIONID, session.Result);
                sessionId = session.Result;

                // update the token expiration to 1 day 
                var tokenLifetime = new TimeSpan(1, 0, 0, 0);
                var sessionTokenOption = new LogiSessionTokenOptionsDto() { SessionId = sessionId, TokenLifetime = tokenLifetime };

                var dataDiscoveryToken = await _sessionService.GetDataDiscoveryToken(session.Result);
                if (!dataDiscoveryToken.IsSuccess)
                    return GetError<IDictionary<string, string>>(log, new List<string>() { errorTokenMessage });
                sessionAndSessionToken.Add(LogiConstants.DATADISCOVERYSESSIONTOKEN, dataDiscoveryToken.Result);
                result.Result = sessionAndSessionToken;
                result.IsSuccess = true;

            }
            return result;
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
            var adminSession = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            if (string.IsNullOrEmpty(adminSession))
            {
                var errorMessage = LogiConstants.EXPECTED_ADMIN_SESSION_ERROR;
                return GetError<LogiUserMappingDto>(log, new List<string>() { errorMessage });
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
                return GetError<LogiUserMappingDto>(log, existingLogiUser.ValidationMessages);
            }
            if (existingLogiUser.Result == null)
            {
                log.Information(CREATE_ACCOUNT_MESSAGE);
                var account = await _accountService.CreateAccount(userDetail, adminSession);
                if (!account.IsSuccess)
                {
                    return GetError<LogiUserMappingDto>(log, account.ValidationMessages);
                }
                await SetLogiDetails(result, account.Result, adminSession);
            }
            else
            {
                await SetLogiDetails(result, existingLogiUser.Result, adminSession);
            }
            log.Information(UPDATE_USER_MAPPING_MESSAGE);

            var isLogiUserMappingUpdated = _logiUserRepository.UpdateLogiUserMapping(result, userDetail.UserId);
            if (!isLogiUserMappingUpdated)
            {
                return GetError<LogiUserMappingDto>(log, new List<string>() { LogiConstants.EXPECTED_ACCOUNT_CREATION_ERROR });
            }
            var isDefaultProjectSetup = await SetDefaultProjectToUser(result.DundasUserId);
            if (!isDefaultProjectSetup.IsSuccess)
            {
                return GetError<LogiUserMappingDto>(log, new List<string>() { DEFAULT_PROJECT_SETUP_ERROR_MESSAGE });
            }

            return new LogiAPIResponseDTO<LogiUserMappingDto>() { Result = result, IsSuccess = true };
        }

        private async Task<LogiAPIResponseDTO<bool>> SetDefaultProjectToUser(Guid userId)
        {
            var defaultProject = await GetDefaultProject();
            //Set Default Project
            if (defaultProject != null)
            {
                return await _accountService.SetDefaultProjectToUser(userId, defaultProject.Id);
            }
            return new LogiAPIResponseDTO<bool>() { Result = false, IsSuccess = false };
        }

        /// <summary>
        /// Get Default Project
        /// </summary>
        /// <returns></returns>
        public async Task<LogiProjectDataDto> GetDefaultProject()
        {
            var projects = await _accountService.GetAllProjects();
            if (!projects.IsSuccess)
                return null;
            var defaultProject = projects.Result.FirstOrDefault(x => x.Name == ConfigurationManager.AppSettings[LogiConstants.LOGI_DEFAULT_PROJECT]);
            return defaultProject;
        }

        /// <summary>
        /// Allocate group access to created user as per the role
        /// </summary>
        /// <param name="account"></param>
        private async Task<bool> UserRoleGroupManagement(Guid logiAccountId, LogiAccountDto account)
        {
            //Get all user role groups
            var userGroups = await _groupService.GetMemberOf(new LogiMemberOfOptionsDto() { Id = logiAccountId, IncludeInherited = true });
            if (!userGroups.IsSuccess)
                return false;
            //Get Logged in role group
            var loggedInRoleGroup = await _logiUserRepository.GetLogiGroupIdAndPrivilegeFlag(account.RoleId, account.SecurityLevel);
            if (loggedInRoleGroup.GroupId == Guid.Empty)
            {
                var isRoleSynched = await _groupService.SyncRoleToGroupAsync(account.UserId);
                if (isRoleSynched.Successful)
                    loggedInRoleGroup = await _logiUserRepository.GetLogiGroupIdAndPrivilegeFlag(account.RoleId, account.SecurityLevel);
                else
                    return false;
            }
            //Update Composer Role Privilege if Group privilege not synced
            if (!loggedInRoleGroup.IsComposerGroupPrivilegesAdded)
                await AssignComposerGroupPrivilege(loggedInRoleGroup.GroupId);

            //Sync Report Role privileges
            var allReportRolePrivilegesSync = await _groupService.AssignReportRolePrivileges(account.UserId);
            if (!allReportRolePrivilegesSync.IsSuccess)
                return false;
            var groupOptions = userGroups.Result.Where(x => x.MemberInfo.DisplayName.Contains(ROLE_GROUP_NAME_INITIAL))
                                          .Select(x => x.Id).ToArray();
            var modifyGroupOptions = new LogiModifyGroupOptionsDTO()
            {
                AccountIds = groupOptions,
                GroupIds = groupOptions
            };
            var alreadyAdded = false;
            //If Role changed from Logged in Role then Delete from role groups
            if (modifyGroupOptions.AccountIds.Count() > 0)
            {
                if (modifyGroupOptions.AccountIds.Contains(loggedInRoleGroup.GroupId)
                    && modifyGroupOptions.AccountIds.Count() == 1)
                    alreadyAdded = true;
                else
                    await _groupService.RemoveMemberFromGroups(logiAccountId.ToString(), modifyGroupOptions);
            }
            //Add logged in role group membership
            var groupMember = new LogiAddGroupMemberDTO() { AccountIds = new Guid[] { logiAccountId } };
            if (!alreadyAdded)
            {
                var isGroupAdded = await _groupService.AddGroupMember(loggedInRoleGroup.GroupId, groupMember);
                if (!isGroupAdded.IsSuccess)
                    return false;
            }

            return true;
        }

        private async Task AssignComposerGroupPrivilege(Guid groupId)
        {
            var updateComposerGroupPrivilege = await _groupService.AssignCommonPrivilegesToComposerGroupAsync(groupId.ToString());
            if (updateComposerGroupPrivilege.IsSuccess)
            {
                var composerGroupPrvilegeUpdate = await _groupService.UpdateComposerGroupPrivilegeFlag(groupId);
                if (!composerGroupPrvilegeUpdate.Successful)
                    log.Error(COMPOSER_PRIVILEGE_FLAG_ERROR_MESSAGE, groupId);
            }
            else
                log.Error(COMPOSER_PRIVILEGE_FLAG_ERROR_MESSAGE, groupId);
        }

        /// <summary>
        /// User custom attribute management
        /// </summary>
        /// <param name="account"></param>
        private async Task<bool> UserAttibuteManagement(Guid logiAccountId, LogiAccountDto account, int showParametersOnReports)
        {
            //Update Custom Attribute
            var isCustomAttributeProccesed = await _accountService.UpdateCustomAttribute(logiAccountId, account.CompanyId, account.UserId, showParametersOnReports);
            if (!isCustomAttributeProccesed)
                return false;
            return true;
        }

        /// <summary>
        /// Create LogOn User session
        /// </summary>
        /// <param name="name"></param>
        /// <param name="errorMessage"></param>
        /// <returns>session with response of LogiAPIResponseDTO</returns>
        private async Task<LogiAPIResponseDTO<string>> CreateSession(string name, string errorMessage)
        {
            log.Information(CREATE_LOGI_LOGIN_TOKEN_MESSAGE);
            var logOnTokenResponse = await _sessionService.CreateLogOnToken(name);

            if (!logOnTokenResponse.IsSuccess)
            {
                return GetError(errorMessage, logOnTokenResponse.ValidationMessages);
            }
            var logOnToken = new LogOnTokenRequest { LogOnToken = logOnTokenResponse.Result.LogOnToken.ToString() };
            log.Information(CREATE_LOGI_USER_SESSION_MESSAGE);
            var session = await _sessionService.CreateUserSession(logOnToken);
            if (!session.IsSuccess || string.IsNullOrEmpty(session.Result.SessionId))
            {
                return GetError(errorMessage, session.ValidationMessages);
            }
            return new LogiAPIResponseDTO<string>() { Result = session.Result.SessionId, IsSuccess = true };
        }

        private async Task SetLogiDetails(LogiUserMappingDto result, LogiAccountDataDTO accountResult, string adminToken)
        {
            result.DundasUserId = accountResult.Id;
            result.LogiUserName = accountResult.Name;
            //Call method to set composer id in logi.
            var res = await _accountService.GetLogiComposerByName(accountResult.Name, adminToken);
            if (res != null && res.Result != null)
            {
                // Add composer Id in table
                result.ComposerUserId = res.Result.Content.FirstOrDefault()?.Id;
            }
        }
        private LogiAPIResponseDTO<string> GetError(string errorMessage, IList<string> errors)
        {
            var errorResponse = GetError<string>(log, errors);
            errorResponse.Result = errorMessage;
            return errorResponse;
        }
        private LogiAPIResponseDTO<Type> GetError<Type>(Serilog.ILogger log, IList<string> validationMessages)
        {
            log.Error("Validation Error: {ValidationMessages}", validationMessages);
            return new LogiAPIResponseDTO<Type>() { ValidationMessages = validationMessages, IsSuccess = false };
        }
    }
}