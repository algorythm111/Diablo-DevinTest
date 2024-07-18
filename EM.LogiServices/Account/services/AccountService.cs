using EM.DTO.LOGI;
using EM.LogiServices.Account.Interfaces;
using System;


namespace EM.LogiServices.Account.Services
{
    internal class AccountService : IAccountService
    {
        /// <summary>
        /// Creates Account on Logi Symphony
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <param name="userName"></param>
        /// <param name="seatKind"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public AccountDataDTO CreateAccount(string emailAddress, string userName, SeatKindDTO seatKind, string password = null)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// check whether Logi Symphony user account exists
        /// /// </summary> 
        /// <param name="emailAddress"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public bool HasAccount(string emailAddress)
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// Log In
        /// </summary>
        /// <param name="logOnDto"></param>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public string LogOn(LogOnDTO logOnDto)
        {
            throw new NotImplementedException();
        }
    }
}
