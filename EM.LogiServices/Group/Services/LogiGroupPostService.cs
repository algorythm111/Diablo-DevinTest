
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiGroupPostService : ILogiGroupPostService
    {
        private  const string LOGI_GROUP_ROUTE = "Group/";

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPostDTO> response = new LogiAPIResponseDTO<LogiGroupDataPostDTO>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (string.IsNullOrWhiteSpace(adminCreds.userName) && string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = LogiAPICallHelper.GetAuthHeader(token); ;

                response = await LogiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(groupData, LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }
    }
}
