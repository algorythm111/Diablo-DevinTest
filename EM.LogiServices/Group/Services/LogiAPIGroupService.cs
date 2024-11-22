
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Common;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Services
{
    public class LogiApiGroupService : ILogiApiGroupService, ILogiComposerAPIGroupService
    {
        private const string LOGI_GROUP_ROUTE = "Group/";
        private const string LOGI_ADD_GROUPMEMBERS = "Group/AddMembers/";
        private const string LOGI_REMOVE_GROUPMEMBERS = "Group/RemoveMembers/";
        private const string LOGI_FETCH_GROUPMEMBERS = "Group/GetMembers/";
        private const string LOGI_FETCH_GROUPMEMBEROF = "Group/GetMemberOf/";
        private const string LOGI_REMOVE_MEMBER_FROM_GROUPS = "Group/RemoveMemberFromGroups/";
        private const string LOGI_GET_GROUP_QUERY = "Group/Query/";
        private const string LOGI_DATA_DISCOVERY_URL = "Session/DataDiscoveryToken/";
        private const string LOGI_DATA_DISCOVERY_GROUPS = "groups/";

        private readonly string LOGI_DATASOURCE_PERMISSION = "/sources/{0}/acls/bulk";
        private const string LOGI_GROUP_REMOVE_GROUP_MEMBERS_SUCCESS = "Group Members deleted successfully";
        private const string LOGI_REMOVE_MEMBER_FROM_ALL_GROUP_SUCCESS = "Member deleted successfully from all the given groups";
        private const string LOGI_GROUP_ADD_GROUP_MEMBERS_SUCCESS = "Group Members added successfully";
        private readonly ILogiAPICallHelper _logiAPICallHelper;
        private readonly ILogiAPIUserSessionManagement _logiAPIUserSessionManagement;

        public LogiApiGroupService(ILogiAPICallHelper logiAPICallHelper, ILogiAPIUserSessionManagement logiAPIUserSessionManagement)
        {
            this._logiAPICallHelper = logiAPICallHelper;
            this._logiAPIUserSessionManagement = logiAPIUserSessionManagement;
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPostDTO> response = new LogiAPIResponseDTO<LogiGroupDataPostDTO>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.PostAsync<LogiGroupDataPostDTO, LogiGroupDataPostDTO>(groupData, LOGI_GROUP_ROUTE, headers);
            }

            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid groupId, LogiAddGroupMemberDTO groupData)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                var result = await _logiAPICallHelper.PostAsync<LogiAddGroupMemberDTO, LogiGroupMemberResponseDTO>(groupData, LOGI_ADD_GROUPMEMBERS + $"/{groupId}/", headers);
                response.StatusCode = result.StatusCode;
                response.IsSuccess = result.IsSuccess;
                if (result.IsSuccess)
                    response.Result = LOGI_GROUP_ADD_GROUP_MEMBERS_SUCCESS;
            }
            return response;

        }

        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId)
        {
            LogiAPIResponseDTO<HttpResponseMessage> response = new LogiAPIResponseDTO<HttpResponseMessage>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.DeleteAsync<HttpResponseMessage>(LOGI_GROUP_ROUTE + $"/{groupId}/", headers);
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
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
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.GetAsync<List<List<LogiGetMemberInfoDto>>>(LOGI_FETCH_GROUPMEMBERS + $"/{groupId}/", headers);
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto groupData)
        {
            LogiAPIResponseDTO<LogiGroupDataPutDto> response = new LogiAPIResponseDTO<LogiGroupDataPutDto>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.PutAsync<LogiGroupDataPutDto, LogiGroupDataPutDto>(groupData, LOGI_GROUP_ROUTE + $"/{groupData.Id}/", headers);
            }

            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails)
        {
            LogiAPIResponseDTO<string> response = new LogiAPIResponseDTO<string>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                var result = await _logiAPICallHelper.PostAsync<LogiModifyGroupOptionsDTO, LogiGroupMemberResponseDTO>(groupDetails, LOGI_REMOVE_MEMBER_FROM_GROUPS + $"/{id}/", headers);
                response.IsSuccess = result.IsSuccess;
                response.StatusCode = result.StatusCode;
                if (result.IsSuccess)
                    response.Result = LOGI_REMOVE_MEMBER_FROM_ALL_GROUP_SUCCESS;
            }

            return response;
        }
        /// <summary>
        /// Gets the groups that the account/group is a member of.
        /// </summary>
        /// <param name="memberOfOptionsDto"></param>
        /// <returns>LogiMemberOfDataDto</returns>
        public async Task<LogiAPIResponseDTO<List<LogiMemberOfDataDto>>> GetMemberOf(LogiMemberOfOptionsDto memberOfOptionsDto)
        {
            var response = new LogiAPIResponseDTO<List<LogiMemberOfDataDto>>();
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.PostAsync<LogiMemberOfOptionsDto, List<LogiMemberOfDataDto>>(memberOfOptionsDto, LOGI_FETCH_GROUPMEMBEROF, headers);
            }
            return response;
        }

        /// <summary>
        /// Gets the group by name
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns>LogiGroupDataDto</returns>
        public async Task<LogiAPIResponseDTO<List<LogiGroupDataDto>>> GetAllGroups()
        {
            var response = new LogiAPIResponseDTO<List<LogiGroupDataDto>>();
            var input = new LogiGetGroupsOptionsDto
            {
                QueryGroupsOptions = new QueryGroupsOptions
                {
                    PageNumber = 1,
                    PageSize = 500
                }
            };
            var headers = await GenerateHeader();
            if (headers != null)
            {
                response = await _logiAPICallHelper.PostAsync<LogiGetGroupsOptionsDto, List<LogiGroupDataDto>>(input, LOGI_GET_GROUP_QUERY, headers);
            }
            return response;
        }

        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> SetGroupDatasourcePermissionAsync(string sourceId, List<LogiDatasourceDto> datasourceDto)
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };

            var response = await _logiAPICallHelper.PutAsync<List<LogiDatasourceDto>, HttpResponseMessage>(datasourceDto, string.Format(LOGI_DATASOURCE_PERMISSION, sourceId), token, LogiServiceTypeEnum.Composer);
            return response;
        }

        /// <summary>
        /// Update Composer Group
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> UpdateComposerGroupAsync(LogiComposerGroupDTO groupData)
        {
            LogiAPIResponseDTO<HttpResponseMessage> response = new LogiAPIResponseDTO<HttpResponseMessage>();
            Dictionary<string, IEnumerable<string>> token = await GetDataDiscoveryToken();
            response = await _logiAPICallHelper.PutAsync<LogiComposerGroupDTO, HttpResponseMessage>(groupData, LOGI_DATA_DISCOVERY_GROUPS, token, LogiServiceTypeEnum.Composer);

            return response;
        }

        /// <summary>
        /// Get Composer Group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        public async Task<LogiAPIResponseDTO<LogiComposerGroupDTO>> GetComposerGroup(string groupId)
        {

            Dictionary<string, IEnumerable<string>> token = await GetDataDiscoveryToken();
            var response = await _logiAPICallHelper.GetAsync<LogiComposerGroupDTO>(LOGI_DATA_DISCOVERY_GROUPS + $"{groupId}", token, LogiServiceTypeEnum.Composer);
            return response;
        }

        private async Task<Dictionary<string, IEnumerable<string>>> GenerateHeader()
        {
            var token = await _logiAPIUserSessionManagement.GetAdminSessionIdAsync();
            var headers = _logiAPICallHelper.GetAuthHeader(token);
            return headers;
        }

        private async Task<Dictionary<string, IEnumerable<string>>> GetDataDiscoveryToken()
        {
            var headers = await GenerateHeader();
            var result = await _logiAPICallHelper.GetAsync<string>(LOGI_DATA_DISCOVERY_URL, headers);

            var token = new Dictionary<string, IEnumerable<string>>() {
                        { LogiConstants.AUTHORIZATION, new string[] { $"{LogiConstants.BEARER} {result.Result}" } }
                    };
            return token;
        }

    }
}
