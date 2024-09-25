
using EM.DTO.Logi;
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
        /// Gets the group detail by name
        /// </summary>
        /// <param name="groupName"></param>
        /// <returns>LogiGroupDataDto</returns>
        Task<LogiAPIResponseDTO<List<LogiGroupDataDto>>> GetGroupByGroupName(string groupName);
    }
}
