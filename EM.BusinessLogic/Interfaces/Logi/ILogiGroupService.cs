using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using EM.DTO.Logi.Datasource;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data);

        Task<LogiAPIResponseDTO<string>> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, LogiAddGroupMemberDTO groupData);

        Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId);

        Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto data);
        Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails);

        /// <summary>
        /// Gets the groups that the account/group is a member of.
        /// </summary>
        /// <param name="memberOfOptionsDto"></param>
        /// <returns>LogiMemberOfDataDto</returns>
        Task<LogiAPIResponseDTO<List<LogiMemberOfDataDto>>> GetMemberOf(LogiMemberOfOptionsDto memberOfOptionsDto);

        /// <summary>
        /// Sync EM Role(s) with Logi Group(s).
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SyncRoleToGroupAsync(int userId);
        /// <summary>
        /// Assign Role Privileges to MVP Report
        /// </summary>
        /// <param name="userId"></param>
        /// <returns>bool</returns>
        Task<LogiAPIResponseDTO<bool>> AssignReportRolePrivileges(decimal userId);

        /// <summary>
        /// Set Group Datasource Permission
        /// </summary>
        /// <param name="sourceId"></param>
        /// <param name="datasourceDto"></param>
        /// <param name="userId"></param>
        /// <param name="roleId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<HttpResponseMessage>> SetGroupDatasourcePermissionAsync(string sourceId, List<LogiDatasourceDto> datasourceDto, decimal userId, int roleId);
       
        /// <summary>
        /// Update Composer Group Privilege Flag
        /// </summary>
        /// <param name="groupId"></param>
        Task<ISaveResult> UpdateComposerGroupPrivilegeFlag(Guid groupId);

        /// <summary>
        /// Assign Common Privileges To Composer Group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<bool>> AssignCommonPrivilegesToComposerGroupAsync(string groupId);
    }
}
