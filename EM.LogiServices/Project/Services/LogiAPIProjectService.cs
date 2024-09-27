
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

        public async Task<LogiAPIResponseDTO<LogiProjectDataDto>> GetProjectDetails(LogiProjectDTO data, string sessionId)
        {
            LogiAPIResponseDTO<LogiProjectDataDto> response = new LogiAPIResponseDTO<LogiProjectDataDto>();
            var headers = GetAuthHeader(sessionId);
            if (headers == null)
            {
                return await Task.FromResult(response);
            }

            return await _logiAPICallHelper.GetAsync<LogiProjectDataDto>(LOGI_GET_PROJECT_ROUTE + $"{data.ProjectId}/", headers);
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
