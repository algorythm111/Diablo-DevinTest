using EM.DTO.Logi;
using Serilog;
using System.Collections.Generic;

namespace EM.BusinessLogic.Services
{
    /// <summary>
    /// Manage common methods which can be share across services
    /// </summary>
    public static class CommonService
    {
        /// <summary>
        /// Log error and return error
        /// </summary>
        /// <param name="log"></param>
        /// <param name="validationMessages"></param>
        /// <returns></returns>
        internal static LogiAPIResponseDTO<Type> GetError<Type>(ILogger log, IList<string> validationMessages)
        {
            log.Error(string.Join(" ", validationMessages));
            return new LogiAPIResponseDTO<Type>() { ValidationMessages = validationMessages, IsSuccess = false };
        }

    }
}