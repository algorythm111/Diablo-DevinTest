using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data);

        Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions);

        Task<LogiAPIResponseDTO<string>> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, LogiAddGroupMemberDTO groupData);

        Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId);

        Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto data);
        Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails);

        /// <summary>
        /// Sync EM Role(s) with Logi Group(s).
        /// </summary>
        /// <param name="userId"></param>
        /// <param name="ct"></param>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SyncRoleToGroupAsync(int userId, CancellationToken ct = default);
    }
}
