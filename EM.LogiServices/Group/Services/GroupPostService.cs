
using EM.DTO.Logi;
using EM.DTO.LOGI;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class GroupPostService : IGroupPostService
    {
        public async Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroup(GroupDataDTO groupData)
        {
            LogiAPIResponseDTO<GroupDataDTO> response = null;
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (adminCreds.Length > 0)
            {
                var userame = adminCreds[0];
                var pwd = adminCreds[1];

                var token = LogiAPICallHelper.GetAdminLoginToken(userame, pwd);
                var headers = new Dictionary<string, IEnumerable<string>>();
                headers.Add("Authorization", new string[] { $"Bearer {token}" });

                response = await LogiAPICallHelper.PostAsync<GroupDataDTO, GroupDataDTO>(groupData, Constants.LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }

        public Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroupMember(string groupId, ModifyGroupOptionsDTO options)
        {
            throw new System.NotImplementedException();
        }
    }
}
