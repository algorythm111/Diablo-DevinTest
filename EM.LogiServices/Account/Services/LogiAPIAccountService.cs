using EM.DTO.Logi;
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
        private ILogiAPICallHelper _logiAPICallHelper;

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
                EmailAddress=userDetail.EmailAddress,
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

    }
}
