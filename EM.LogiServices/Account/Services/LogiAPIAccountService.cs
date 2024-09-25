using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using System.Web.Security;


namespace EM.LogiServices.Account.Services
{
    public class LogiApiAccountService : ILogiApiAccountService
    {
        private const string LOGI_ACCOUNT_ROUTE = "Account/";
        private const string LOGI_ACCOUNT_NAME_ROUTE = LOGI_ACCOUNT_ROUTE + "Name/";
        private const string LOGI_ACCOUNT_UPDATE_CUSTOM_ATTRIBUTE_ROUTE = LOGI_ACCOUNT_ROUTE + "UpdateCustomAttributesForAccount/";
        private const string LOGI_PROJECT_ROUTE = "Project/";
        private const string LOGI_ACCOUNT_USER_DATA_ROUTE = LOGI_ACCOUNT_ROUTE + "UserData/";
        private const string LOGI_PROJECT_KEY_VALUE = "dundas_webapp_projectid";
        private const string LOGI_COMPOSER_GET_BY_NAME = "users/autocomplete";
        private const string LOGI_DATA_DISCOVERY_URL = "Session/DataDiscoveryToken/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiAccountService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }

        /// <summary>
        /// Creates Account on Logi Symphony
        /// </summary>
        /// <param name="name"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="sessionId"></param>
        /// <returns>LogiAPIResponseDTO<AccountDataDTO></returns>
        public async Task<LogiAPIResponseDTO<LogiAccountDataDTO>> CreateAccount(LogiUserDetailDTO userDetail, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            List<CustomAttributeData> customAttributes = await GetCustomAttributes(userDetail.UserId, userDetail.CompanyId, headers);
            LogiAccountDataDTO accountData = new LogiAccountDataDTO
            {
                Name = userDetail.Name,
                Id = Guid.NewGuid(),
                AccountType = LogiConstants.DEFAULT_ACCOUNT_TYPE,
                SeatKind = LogiSeatKindDTO.PowerUser,
                Password = Membership.GeneratePassword(25, 10),
                DisplayName = userDetail.DisplayName,
                EmailAddress = userDetail.EmailAddress,
                CustomAttributes = customAttributes
            };
            var response = await _logiAPICallHelper.PostAsync<LogiAccountDataDTO, LogiAccountDataDTO>(accountData, LOGI_ACCOUNT_ROUTE, headers);
            return response;
        }

        /// <summary>
        /// Custom Attributes
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="headers"></param>
        /// <returns>List<CustomAttributeData></returns>
        private async Task<List<CustomAttributeData>> GetCustomAttributes(int userId, int companyId, Dictionary<string, IEnumerable<string>> headers)
        {
            var customAttributes = new List<CustomAttributeData>();
            var response = await _logiAPICallHelper.GetAsync<List<LogiCustomAttributeDTO>>(LogiConstants.LOGI_CUSTOM_ATTRIBUTE_ROUTE, headers);
            if (response.IsSuccess && response.Result.Count > 0)
            {
                foreach (var customAttribute in response.Result)
                {
                    if (customAttribute.Value.Name == LogiConstants.CUSTOM_ATTRIBUTE_USER_ID)
                        customAttributes.Add(SetCustomAttribute(customAttribute, userId));
                    if (customAttribute.Value.Name == LogiConstants.CUSTOM_ATTRIBUTE_COMPANY_ID)
                        customAttributes.Add(SetCustomAttribute(customAttribute, companyId));
                }
            }
            return customAttributes;
        }

        /// <summary>
        /// Set Custom Attribute Value
        /// </summary>
        /// <param name="customAttribute"></param>
        /// <param name="customAttributeValue"></param>
        /// <returns>CustomAttributeData</returns>
        private CustomAttributeData SetCustomAttribute(LogiCustomAttributeDTO customAttribute, int customAttributeValue)
        {
            return new CustomAttributeData
            {
                Key = customAttribute.Key,
                Value = new Value
                {
                    AttributeId = customAttribute.Key,
                    SingleValue = customAttributeValue.ToString(),
                    Values = new List<string> { customAttributeValue.ToString() }
                }
            };
        }

        /// <summary>
        /// Get Logi Symphony user account by name
        /// /// </summary> 
        /// <param name="name"></param>
        /// <param name="sessionId"></param>
        /// <returns>LogiAPIResponseDTO<AccountDataDTO></returns>
        public async Task<LogiAPIResponseDTO<LogiAccountDataDTO>> GetAccountByName(string name, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            var response = await _logiAPICallHelper.PostAsync<string, LogiAccountDataDTO>(name, LOGI_ACCOUNT_NAME_ROUTE, headers);
            //Not found is expected exception
            if (response.Errors != null
                && response.Errors.Any(x => x.ExceptionType.Contains(LogiConstants.EXPECTED_EXCEPTION_NOT_FOUND)))
                response.IsSuccess = true;

            return response;
        }
        /// <summary>
        /// Update Custom Attribute for User
        /// </summary>
        /// <param name="logiAccountId"></param>
        /// <param name="companyId"></param>
        /// <param name="userId"></param>
        /// <param name="showParametersOnReports"></param>
        /// <returns>Boolean</returns>
        public async Task<bool> UpdateCustomAttribute(Guid logiAccountId, int companyId, int userId, int showParametersOnReports)
        {
            var adminHeader = await GetAdminHeader();
            if (adminHeader != null)
            {
                var customAtrributes = await _logiAPICallHelper.GetAsync<List<LogiCustomAttributeDTO>>(LogiConstants.LOGI_CUSTOM_ATTRIBUTE_ROUTE, adminHeader);
                if (!customAtrributes.IsSuccess)
                    return false;
                var companyCustomAttribute = customAtrributes.Result.FirstOrDefault(x => x.Value.Name == LogiConstants.CUSTOM_ATTRIBUTE_COMPANY_ID);
                var showParamsOnReportsCustomAttribute = customAtrributes.Result.FirstOrDefault(x => x.Value.Name == LogiConstants.CUSTOM_ATTRIBUTE_SHOWPARAMETERSONREPORT);
                var userIdCustomAttribute = customAtrributes.Result.FirstOrDefault(x => x.Value.Name == LogiConstants.CUSTOM_ATTRIBUTE_USER_ID);
                var customAtrributeList = new List<CustomAttributeData>(){
                    new CustomAttributeData
                    {
                        Key = companyCustomAttribute?.Key,
                        Value = new Value
                        {
                            AttributeId = companyCustomAttribute?.Key,
                            SingleValue = companyId.ToString(),
                            Values = new List<string>() { companyId.ToString() }
                        }
                    },
                    new CustomAttributeData
                    {
                        Key = showParamsOnReportsCustomAttribute?.Key,
                        Value = new Value
                        {
                            AttributeId = showParamsOnReportsCustomAttribute?.Key,
                            SingleValue = showParametersOnReports.ToString(),
                            Values = new List<string>() { showParametersOnReports.ToString() }
                        }
                    },
                    new CustomAttributeData
                    {
                        Key = userIdCustomAttribute?.Key,
                        Value = new Value
                        {
                            AttributeId = userIdCustomAttribute?.Key,
                            SingleValue = userId.ToString(),
                            Values = new List<string>() { userId.ToString() }
                        }
                    }
                };

                var updateCustomAttribute = await _logiAPICallHelper.PostAsync<List<CustomAttributeData>, LogiAccountDataDTO>(customAtrributeList, LOGI_ACCOUNT_UPDATE_CUSTOM_ATTRIBUTE_ROUTE + logiAccountId, adminHeader);
                if (updateCustomAttribute.IsSuccess)
                    return true;
            }
            return false;
        }

        public async Task<LogiAPIResponseDTO<bool>> SetDefaultProjectToUser(Guid logiUserId, Guid defaultProjectId)
        {
            var adminHeader = await GetAdminHeader();
            if (defaultProjectId == Guid.Empty)
                return new LogiAPIResponseDTO<bool> { IsSuccess = false, Result = false, StatusCode = System.Net.HttpStatusCode.BadRequest };

            var userData = new LogiWriteUserDataOptionsDto()
            {
                Key = LOGI_PROJECT_KEY_VALUE,
                Value = defaultProjectId.ToString(),
            };
            var response = await _logiAPICallHelper.PostAsync<LogiWriteUserDataOptionsDto, bool>(userData, LOGI_ACCOUNT_USER_DATA_ROUTE + logiUserId, adminHeader);
            if (response.IsSuccess)
                response.Result = true;
            return response;
        }

        public async Task<LogiAPIResponseDTO<List<LogiProjectDataDto>>> GetAllProjects()
        {
            var adminHeader = await GetAdminHeader();
            return await _logiAPICallHelper.GetAsync<List<LogiProjectDataDto>>(LOGI_PROJECT_ROUTE, adminHeader);
        }

        private async Task<Dictionary<string, IEnumerable<string>>> GetAdminHeader()
        {
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token);
                return headers;
            }
            return null;
        }

        #region Composer Service
        public async Task<LogiAPIResponseDTO<ComposerByName>> GetLogiComposerByName(string name, string adminToken)
        {
            LogiAPIResponseDTO<ComposerByName> response = new LogiAPIResponseDTO<ComposerByName>();
            if (!string.IsNullOrWhiteSpace(adminToken))
            {
                var headers = _logiAPICallHelper.GetAuthHeader(adminToken);
                var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

                var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };
                response = await _logiAPICallHelper.GetAsync<ComposerByName>(LOGI_COMPOSER_GET_BY_NAME + "?query=" + name, token, LogiServiceTypeEnum.Composer);
            }
            return response;
        }
        #endregion
    }
}
