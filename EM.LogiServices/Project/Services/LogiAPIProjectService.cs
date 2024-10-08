
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Services
{
    public class LogiApiProjectService : ILogiApiProjectService
    {
        private const string LOGI_GET_PROJECT_ROUTE = "PROJECT/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiProjectService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }
        /// <summary>
        /// Getting project details based on Logi project id.
        /// </summary>
        /// <param name="data"></param>
        /// <param name="sessionId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);

            return await _logiAPICallHelper.GetAsync<LogiProjectDataDto>(LOGI_GET_PROJECT_ROUTE + $"{data.ProjectId}/", headers);
        }
    }
}
