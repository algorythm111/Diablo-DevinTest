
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
    }
}
