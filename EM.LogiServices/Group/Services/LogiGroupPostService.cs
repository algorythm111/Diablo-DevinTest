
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
        private const string LOGI_GROUP_ROUTE = "Group/";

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

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid groupId, AddGroupMemberDTO groupData)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>
                {
                    { "Authorization", new string[] { $"Bearer {token}" } }
                };

                response = await LogiAPICallHelper.PostAsync<AddGroupMemberDTO, string>(groupData, "Group/AddMembers/" + $"/{groupId}/", headers);
            }
            return response;

        }

        public async Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>
                {
                    { "Authorization", new string[] { $"Bearer {token}" } }
                };

                response = await LogiAPICallHelper.DeleteAsync<string>(LogiConstants.LOGI_DELETE_GROUP + $"/{groupId}/", headers);
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = LogiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await LogiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = new Dictionary<string, IEnumerable<string>>
                {
                    { "Authorization", new string[] { $"Bearer {token}" } }
                };

                response = await LogiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, string>(deleteOptions, LogiConstants.LOGI_REMOVE_GROUPMEMBERS + $"/{groupId}/", headers);
            }
            return response;
        }
    }
}