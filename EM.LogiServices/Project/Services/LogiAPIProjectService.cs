
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Project.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Project.Services
{
    public class LogiApiProjectService : ILogiApiProjectService
    {
        private const string LOGI_GROUP_ROUTE = "PROJECT/GETALLPROJECTITEMS/";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiProjectService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }

        public async Task<LogiAPIResponseDTO<LogiFileDataDTO>> GetAllManagedProjectItems(LogiProjectDTO data, string sessionId)
        {
            LogiAPIResponseDTO<LogiFileDataDTO> response = new LogiAPIResponseDTO<LogiFileDataDTO>();
            var headers = await GenerateHeader(sessionId);
            if (headers != null)
            {
                response = await _logiAPICallHelper.PostAsync<LogiProjectDTO, LogiFileDataDTO>(data, LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }

        private async Task<Dictionary<string, IEnumerable<string>>> GenerateHeader(string sessionId)
        {
            var headers = _logiAPICallHelper.GetAuthHeader(sessionId);
            return headers;
        }
    }
}
