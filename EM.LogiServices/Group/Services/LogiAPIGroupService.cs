
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiApiGroupService : ILogiApiGroupService
    {
        private  const string LOGI_GROUP_ROUTE = "Group/";
        private ILogiAPICallHelper _logiAPICallHelper;

        public LogiApiGroupService(ILogiAPICallHelper logiAPICallHelper)
        {
            this._logiAPICallHelper = logiAPICallHelper;
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPostDTO> response = new LogiAPIResponseDTO<LogiGroupDataPostDTO>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token); ;

                response = await _logiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(groupData, LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }
    }
}
