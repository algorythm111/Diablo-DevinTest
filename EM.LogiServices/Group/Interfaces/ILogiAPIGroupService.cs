
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface ILogiApiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid groupId, LogiAddGroupMemberDTO groupData);

        Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId);

        Task<LogiAPIResponseDTO<string>> RemoveGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions);
        Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId);
        Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto groupData);
        Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails);
        /// <summary>
        /// Gets the groups that the account/group is a member of.
        /// </summary>
        /// <param name="memberOfOptionsDto"></param>
        /// <returns>LogiMemberOfDataDto</returns>
        Task<LogiAPIResponseDTO<List<LogiMemberOfDataDto>>> GetMemberOf(LogiMemberOfOptionsDto memberOfOptionsDto);
        /// <summary>
        /// Gets all the group detail
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns>LogiGroupDataDto</returns>
        Task<LogiAPIResponseDTO<List<LogiGroupDataDto>>> GetAllGroups();

        /// <summary>
        /// Set permission for Group Datasource
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="datasourceDto"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<HttpResponseMessage>> SetGroupDatasourcePermissionAsync(string sourceId, List<LogiDatasourceDto> datasourceDto);
    }
}
