using EM.DTO.LOGI;
using Serilog;
using System.Collections.Generic;

namespace EM.Services.Services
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
        /// <param name="logOnTokenError"></param>
        /// <param name="errors"></param>
        /// <returns></returns>
        internal static LogiAPIResponseDTO<Type> GetError<Type>(ILogger log, IList<string> errors)
        {
            log.Error(string.Join(" ", errors));
            return new LogiAPIResponseDTO<Type>() { Errors = errors, IsSuccess = false };
        }

    }
}