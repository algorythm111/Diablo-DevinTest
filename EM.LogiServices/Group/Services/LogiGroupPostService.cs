
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiGroupPostService : ILogiGroupPostService
    {
        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPostDTO> response = new LogiAPIResponseDTO<LogiGroupDataPostDTO>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (string.IsNullOrWhiteSpace(adminCreds.userName) && string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>();
                headers.Add("Authorization", new string[] { $"Bearer {token}" });

                response = await LogiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(groupData, LogiConstants.LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (string.IsNullOrWhiteSpace(adminCreds.userName) && string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>();
                headers.Add("Authorization", new string[] { $"Bearer {token}" });

                response = await LogiAPICallHelper.PostAsync<AddGroupMemberDTO, string>(groupData, LogiConstants.LOGI_ADD_GROUPMEMBERS+ $"/{GroupId}/", headers);
            }
            return response;

        }
    }
}