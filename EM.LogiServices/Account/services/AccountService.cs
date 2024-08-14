using EM.DTO.LOGI;
using EM.LogiServices.Account.Interfaces;
using EM.LogiServices.Common;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Web.Security;


namespace EM.LogiServices.Account.Services
{
    public class AccountService : IAccountService
    {
        private const string LOGI_ACCOUNT_ROUTE = "API/Account/";
        private const string LOGI_ACCOUNT_NAME_ROUTE = LOGI_ACCOUNT_ROUTE + "Name/";

        /// <summary>
        /// Creates Account on Logi Symphony
        /// </summary>
        /// <param name="name"></param>
        /// <param name="userId"></param>
        /// <param name="companyId"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<AccountDataDTO>> CreateAccount(string name, int userId, int companyId, string sessionId)
        {
            var headers = LogiAPICallHelper.GetHeader(sessionId);
            AccountDataDTO accountData = new AccountDataDTO
            {
                Name = name,
                Id = Guid.NewGuid(),
                AccountType = Constants.DEFAULT_ACCOUNT_TYPE,
                SeatKind = SeatKindDTO.PowerUser,
                Password = Membership.GeneratePassword(25, 10),
                CustomAttributes = new List<CustomAttributeData> {
                                       new CustomAttributeData
                                          { Key = Constants.CUSTOM_ATTRIBUTE_USER_ID,
                                           Value = new Value{
                                            AttributeId= Constants.CUSTOM_ATTRIBUTE_USER_ID,
                                            SingleValue= userId.ToString(),
                                            Values=new List<string>{ userId.ToString() }
                                            }  },
                                       new CustomAttributeData
                                         { Key = Constants.CUSTOM_ATTRIBUTE_COMPANY_ID,
                                           Value = new Value{
                                            AttributeId= Constants.CUSTOM_ATTRIBUTE_COMPANY_ID,
                                            SingleValue= companyId.ToString(),
                                            Values=new List<string>{ companyId.ToString() }
                                            }  }
                }
            };
            var response = await LogiAPICallHelper.PostAsync<AccountDataDTO, AccountDataDTO>(accountData, LOGI_ACCOUNT_ROUTE, headers);
            return response;
        }

        /// <summary>
        /// Get Logi Symphony user account by name
        /// /// </summary> 
        /// <param name="name"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<AccountDataDTO>> GetAccountByName(string name, string sessionId)
        {
            var headers = LogiAPICallHelper.GetHeader(sessionId);
            var response = await LogiAPICallHelper.PostAsync<string, AccountDataDTO>(name, LOGI_ACCOUNT_NAME_ROUTE, headers);
            return response;
        }

    }
}
