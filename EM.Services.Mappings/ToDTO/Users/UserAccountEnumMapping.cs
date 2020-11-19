using EM.BusinessLogic.Users.Enums;
using EM.Utilities.Extensions;
using NewRelic.Api.Agent;

namespace EM.Services.Mappings.ToDTO.Users
{
    /// <summary>
    /// Converts strings to enums for Automapper
    /// </summary>
    public static class UserAccountEnumMapping
    {
        /// <summary>
        /// get description from user account yes no enum
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static string MapUserAccountYesNo(UserAccountsYesNo input)
        {
            return input.GetDescription();
        }

        /// <summary>
        /// get description from user account status enum
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public static string MapuUserAccountStatus(UserAccountStatus input)
        {
            return input.GetDescription();
        }
    }
}