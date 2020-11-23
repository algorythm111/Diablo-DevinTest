using System;
using EM.BusinessLogic.Users.Enums;
using NewRelic.Api.Agent;

namespace EM.Entities.Helpers
{
    public class UserAccountsYesNoTranslator
    {
        /// <summary>
        /// translate the string input to Yes No Enum
        /// </summary>
        /// <param name="input"></param>
        [Transaction] /// <returns></returns>
        public UserAccountsYesNo TranslateUserAccountsYesNo(string input)
        {
            if(input.ToUpper().Trim() == "N") return UserAccountsYesNo.No;
            if(input.ToUpper().Trim() == "Y") return UserAccountsYesNo.Yes;
            throw new ArgumentException("Cannot translate " + input + " to a UserAccountsYesNo enum");
        }

        /// <summary>
        /// translate Yes No enum to output flag
        /// </summary>
        /// <param name="input"></param>
        /// <returns></returns>
        [Transaction]
        public string TranslateUserAccountsYesNo(UserAccountsYesNo input)
        {
            if (input == UserAccountsYesNo.No) return "N";
            if (input == UserAccountsYesNo.Yes) return "Y";

            throw new ArgumentException("Cannot translate " + input + " to a UserAccountsYesNo string");
        }

    }
}