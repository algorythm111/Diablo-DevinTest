
using EM.DTO.Logi;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiApiGroupService : ILogiApiGroupService
    {
        private const string LOGI_GROUP_ROUTE = "Group/";
        private const string LOGI_ADD_GROUPMEMBERS = "Group/AddMembers/";
        private const string LOGI_REMOVE_GROUPMEMBERS = "Group/RemoveMembers/";
        private const string LOGI_FETCH_GROUPMEMBERS = "Group/GetMembers/";
        private const string LOGI_REMOVE_MEMBER_FROM_GROUPS = "Group/RemoveMemberFromGroups/";
        private const string LOGI_GROUP_DELETE_SUCCESS = "Group deleted successfully";
        private const string LOGI_GROUP_REMOVE_GROUP_MEMBERS_SUCCESS = "Group Members deleted successfully";
        private const string LOGI_REMOVE_MEMBER_FROM_ALL_GROUP_SUCCESS = "Member deleted successfully from all the given groups";
        private const string LOGI_GROUP_ADD_GROUP_MEMBERS_SUCCESS = "Group Members added successfully";
        private readonly ILogiAPICallHelper _logiAPICallHelper;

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

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid groupId, LogiAddGroupMemberDTO groupData)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token);

                response = await _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, string>(groupData, LOGI_ADD_GROUPMEMBERS + $"/{groupId}/", headers);
                if (response.IsSuccess)
                {
                    response.Result = LOGI_GROUP_ADD_GROUP_MEMBERS_SUCCESS;
                }
            }
            return response;

        }

        public async Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token);

                response = await _logiAPICallHelper.DeleteAsync<string>(LOGI_GROUP_ROUTE + $"/{groupId}/", headers);
                if (response.IsSuccess)
                {
                    response.Result = LOGI_GROUP_DELETE_SUCCESS;
                }
        }
            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token);
                response = await _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, string>(deleteOptions, LOGI_REMOVE_GROUPMEMBERS + $"/{groupId}/", headers);
                if (response.IsSuccess)
                {
                    response.Result = LOGI_GROUP_REMOVE_GROUP_MEMBERS_SUCCESS;
                }
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId)
        {
            var response = new LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token);
                response = await _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(LOGI_FETCH_GROUPMEMBERS + $"/{groupId}/", headers);
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPutDto> response = new LogiAPIResponseDTO<LogiGroupDataPutDto>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token); ;

                response = await _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(groupData, LOGI_GROUP_ROUTE + $"/{groupData.Id}/", headers);
            }

            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var adminCreds = _logiAPICallHelper.GetLogiAdminCreds();
            if (!string.IsNullOrWhiteSpace(adminCreds.userName) && !string.IsNullOrWhiteSpace(adminCreds.password))
            {
                var token = await _logiAPICallHelper.GetAdminLoginToken(adminCreds.userName, adminCreds.password);
                var headers = _logiAPICallHelper.GetAuthHeader(token); ;

                response = await _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO,string>(groupDetails, LOGI_REMOVE_MEMBER_FROM_GROUPS + $"/{id}/", headers);
                if(response.IsSuccess)
                {
                    response.Result = LOGI_REMOVE_MEMBER_FROM_ALL_GROUP_SUCCESS;
                }
            }

            return response;
        }

    }
}
