
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Services
{
    public class LogiApiFileService : ILogiApiFileService
    {
        private const string LOGI_QUERY_ROUTE = "File/Query/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiFileService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }

        public async Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId)
        {
            LogiAPIResponseDTO<LogiFileDataDto[]> response = new LogiAPIResponseDTO<LogiFileDataDto[]>();
            var headers = GetAuthHeader(sessionId);
            if (headers == null)
            {
                return await Task.FromResult(response);
            }

            return await _logiAPICallHelper.PostAsync<LogiFileSystemEntriesOptionsDto, LogiFileDataDto[]>(data, LOGI_QUERY_ROUTE, headers);
        }

        /// <summary>
        /// Short hand to get the auth header
        /// </summary>
        /// <param name="sessionId"></param>
        /// <returns>Dictionary<string, IEnumerable<string>></returns>
        public Dictionary<string, IEnumerable<string>> GetAuthHeader(string sessionId)
        {
            return new Dictionary<string, IEnumerable<string>>
            {
                { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {sessionId}" } }
            };
        }
    }
}
