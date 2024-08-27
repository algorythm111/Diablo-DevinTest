using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data);

        Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions);

        Task<LogiAPIResponseDTO<string>> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData);

        Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId);

        Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto data);

        /// <summary>
        /// Sync EM Role(s) with Logi Group(s).
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SyncRoleToGroupAsync(int userId);
    }
}
