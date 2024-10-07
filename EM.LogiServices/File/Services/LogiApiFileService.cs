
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
        /// <summary>
        /// Gets all the dashboard files from Logi Managed Dashboard
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiFileDataDto[]>> QueryFilesFromManagedDashboard(LogiFileSystemEntriesOptionsDto data, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);

            return await _logiAPICallHelper.PostAsync<LogiFileSystemEntriesOptionsDto, LogiFileDataDto[]>(data, LOGI_QUERY_ROUTE, headers);
        }
    }
}
