using EM.BusinessLogic.Users.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.FromDTO.Users
{
    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class ReverseUserAccountEnumMapping
    {
        /// <summary>
        /// get user account yes no enum from description
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static UserAccountsYesNo MapUserAccountYesNo(string input)
        {
            return input.GetValueFromDescription<UserAccountsYesNo>();
        }

        /// <summary>
        /// get user account status enum from description
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static UserAccountStatus MapuUserAccountStatus(string input)
        {
            return input.GetValueFromDescription<UserAccountStatus>();
        }
    }

    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class ReverseUserManagementEnumMapping
    {
        /// <summary>
        /// get the sso federation map field type enum from description
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static SSOFederationMapFieldType MapSsoFederationMapFieldType(string input)
        {
            if (string.IsNullOrWhiteSpace(input))
            {
                return SSOFederationMapFieldType.Unknown;
            }
            return input.GetValueFromDescription<SSOFederationMapFieldType>();
        }
    }
}