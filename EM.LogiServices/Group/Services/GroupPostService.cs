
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
        private const string LOGI_GROUP_ROUTE = "/API/Group/";

        public async Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroup(GroupDataDTO groupData)
        {
            LogiAPIResponseDTO<GroupDataDTO> response = null;
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (string.IsNullOrWhiteSpace(adminCreds.userName) && string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>();
                headers.Add("Authorization", new string[] { $"Bearer {token}" });

                response = await LogiAPICallHelper.PostAsync<GroupDataDTO, GroupDataDTO>(groupData, LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }

        public Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroupMember(string groupId, ModifyGroupOptionsDTO options)
        {
            throw new System.NotImplementedException();
        }
    }
}
