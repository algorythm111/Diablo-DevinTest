using EM.DTO.LOGI;

namespace EM.LogiServices.Account.Interfaces
{
    internal interface IAccountService
    {
        /// <summary>
        /// Query Logi Symphony to check whether an EM user has  Logi Symphony account or not
        /// </summary>
        /// <param name="Id"></param>
        /// <returns>Returns true if account already exists else returns false</returns>
        bool HasAccount(string emailAddress);

        /// <summary>
        /// Creates a new Account in Logi Symphony corresponding to a user in EM 
        /// </summary>
        /// <param name="emailAddress"></param>
        /// <param name="userName"></param>
        /// <param name="seatKind"></param>
        /// <param name="password"></param>
        /// <returns></returns>
        AccountDataDTO CreateAccount(string emailAddress, string userName, SeatKindDTO seatKind, string password = null);

        /// <summary>
        /// This call api to log on to Logi Symphony based on the log on credentilas passed as log on dto
        /// </summary>
        /// <param name="logOnDto"></param>
        /// <returns>session id as string</returns>
        string LogOn(LogOnDTO logOnDto);

    }
}
