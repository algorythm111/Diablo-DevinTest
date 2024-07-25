
using EM.DTO.LOGI;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiGroupPostService : ILogiGroupPostService
    {
        public async Task<LogiAPIResponseDTO<GroupDataPostDTO>> CreateGroup(GroupDataPostDTO groupData)
        {
            LogiAPIResponseDTO<GroupDataPostDTO> response = new LogiAPIResponseDTO<GroupDataPostDTO>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (adminCreds!= null && adminCreds.Length > 0)
            {
                var userame = adminCreds[0];
                var pwd = adminCreds[1];

                var token = await LogiAPICallHelper.GetAdminLoginToken(userame, pwd);
                var headers = new Dictionary<string, IEnumerable<string>>();
                headers.Add("Authorization", new string[] { $"Bearer {token}" });

                response = await LogiAPICallHelper.PostAsync<GroupDataPostDTO, GroupDataPostDTO>(groupData, Constants.LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }
    }
}
