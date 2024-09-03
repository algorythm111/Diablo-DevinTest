using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.BusinessLogic.Users.Enums;
using EM.DTO.Logi;
using EM.DTO.Logi.Enums;
using EM.LogiServices.Group.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiGroupService : ILogiGroupService
    {
        const string READ_ONLY_GROUP_NAME = "Role_{0}_Readonly";
        const string READ_WRITE_GROUP_NAME = "Role_{0}";
        const string READ_ONLY_GROUP_NAME_DESCRIPTION = "{0} Readonly Role Group";
        const string READ_WRITE_GROUP_NAME_DESCRIPTION = "{0} Read-Write Role Group";

        private readonly ILogiApiGroupService _logiGroupService;
        private readonly ILogiGroupRepository _logiGroupRepo;

        public LogiGroupService(ILogiApiGroupService groupService, ILogiGroupRepository logiGroupRepo)
        {
            this._logiGroupService = groupService;
            _logiGroupRepo = logiGroupRepo;
        }

        public Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions)
        {
            throw new System.NotImplementedException();
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data)
        {
            return await this._logiGroupService.CreateGroup(data);
        }

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, LogiAddGroupMemberDTO groupData)
        {
            return await this._logiGroupService.AddGroupMember(GroupId, groupData);
        }

        /// <inheritdoc cref="ILogiGroupService.SyncRoleToGroupAsync"/>
        [Transaction]
        public async Task<ISaveResult> SyncRoleToGroupAsync(int userId, CancellationToken ct)
        {
            var allActiveStandardRoles = await _logiGroupRepo.GetAllActiveStandardRoleAsync(ct);
            var allLogiGroups = await _logiGroupRepo.GetAllLogiGroupAsync(ct);

            var logiGroupToPersist = new List<LogiGroupDbOperation>();
            await CreateLogiGroupAsync(allActiveStandardRoles, allLogiGroups, logiGroupToPersist);
            await DeleteLogiGroupAsync(allActiveStandardRoles, allLogiGroups, logiGroupToPersist);

            var response = await _logiGroupRepo.SaveLogiGroupsAsync(logiGroupToPersist, userId, ct);
            return response;
        }

        public async Task<LogiAPIResponseDTO<HttpResponseMessage>> DeleteGroup(string groupId)
        {
            return await this._logiGroupService.DeleteGroup(groupId);
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveGroupMember(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            return await this._logiGroupService.RemoveGroupMembers(groupId, deleteOptions);
        }

        public async Task<LogiAPIResponseDTO<List<List<LogiGetMemberInfoDto>>>> GetGroupMembersAsync(string groupId)
        {
            return await this._logiGroupService.GetGroupMembersAsync(groupId);
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPutDto>> UpdateGroup(LogiGroupDataPutDto data)
        {
            return await this._logiGroupService.UpdateGroup(data);
        }

        public async Task<LogiAPIResponseDTO<string>> RemoveMemberFromGroups(string id, LogiModifyGroupOptionsDTO groupDetails)
        {
            return await this._logiGroupService.RemoveMemberFromGroups(id, groupDetails);
        }

        /// <summary>
        /// Delete group(s) from LOGI when role is deleted from EM
        /// </summary>
        /// <param name="allActiveStandardRoles"></param>
        /// <param name="allLogiGroups"></param>
        /// <param name="logiGroupToPersist"></param>
        /// <returns>IList<LogiGroupDbOperation></returns>
        [Trace]
        private async Task<IList<LogiGroupDbOperation>> DeleteLogiGroupAsync(IList<EmRoleResult> allActiveStandardRoles, IList<LogiGroupResult> allLogiGroups, IList<LogiGroupDbOperation> logiGroupToPersist)
        {
            var allEmRoles = allActiveStandardRoles.Select(s => s.RoleId);
            var logiGroupToDelete = allLogiGroups.Where(c => !allEmRoles.Contains(c.RoleId));

            foreach (var logiGroup in logiGroupToDelete)
            {
                var deletedGroupResponse = await _logiGroupService.DeleteGroup(logiGroup.GroupId.ToString());
                if (deletedGroupResponse.IsSuccess)
                {
                    logiGroupToPersist.Add(new LogiGroupDbOperation
                    {
                        RoleId = logiGroup.RoleId,
                        GroupId = logiGroup.GroupId,
                        Type = LogiGroupOperationType.Delete
                    });
                }
            }
            return logiGroupToPersist;
        }

        /// <summary>
        /// Create group(s) in LOGI for EM role(s)
        /// </summary>
        /// <param name="allActiveStandardRoles"></param>
        /// <param name="allLogiGroups"></param>
        /// <param name="logiGroupToPersist"></param>
        /// <returns></returns>
        [Trace]
        private async Task<IList<LogiGroupDbOperation>> CreateLogiGroupAsync(IList<EmRoleResult> allActiveStandardRoles, IList<LogiGroupResult> allLogiGroups, IList<LogiGroupDbOperation> logiGroupToPersist)
        {
            var alreadyCreatedLogiGroups = allLogiGroups.Select(s => s.RoleId).Distinct();
            var logiGroupToCreate = allActiveStandardRoles.Where(c => !alreadyCreatedLogiGroups.Contains(c.RoleId));

            foreach (var logiGroup in logiGroupToCreate)
            {
                //For each EM Role, we need to create two logi group (Read-Write, Readonly).
                await CreateLogiGroupForReadWriteAccess(logiGroupToPersist, logiGroup);
                await CreateLogiGroupForReadOnlyAccess(logiGroupToPersist, logiGroup);
            }
            return logiGroupToPersist;
        }

        [Trace]
        private async Task CreateLogiGroupForReadOnlyAccess(IList<LogiGroupDbOperation> logiGroupToPersist, EmRoleResult logiGroup)
        {
            var logiReadOnlyGroupCreateData = CreateDataForLogiGroup(logiGroup.RoleName, true);
            var createdReadonlyGroupResponse = await _logiGroupService.CreateGroup(logiReadOnlyGroupCreateData);
            if (createdReadonlyGroupResponse.IsSuccess)
            {
                logiGroupToPersist.Add(new LogiGroupDbOperation
                {
                    RoleId = logiGroup.RoleId,
                    GroupId = createdReadonlyGroupResponse.Result.Id,
                    GroupName = logiReadOnlyGroupCreateData.Name,
                    SecurityLevel = (short)LegacySecurityLevel.Read
                });
            }
        }

        [Trace]
        private async Task CreateLogiGroupForReadWriteAccess(IList<LogiGroupDbOperation> logiGroupToPersist, EmRoleResult logiGroup)
        {
            var logiGroupCreateData = CreateDataForLogiGroup(logiGroup.RoleName);
            var createdGroupResponse = await _logiGroupService.CreateGroup(logiGroupCreateData);
            if (createdGroupResponse.IsSuccess)
            {
                logiGroupToPersist.Add(new LogiGroupDbOperation
                {
                    RoleId = logiGroup.RoleId,
                    GroupId = createdGroupResponse.Result.Id,
                    GroupName = logiGroupCreateData.Name,
                    SecurityLevel = (short)LegacySecurityLevel.ReadWrite
                });
            }
        }

        [Trace]
        private LogiGroupDataPostDTO CreateDataForLogiGroup(string roleName, bool readOnly = false)
        {
            var groupName = readOnly ? string.Format(READ_ONLY_GROUP_NAME, roleName) : string.Format(READ_WRITE_GROUP_NAME, roleName);
            var groupDescription = readOnly ? string.Format(READ_ONLY_GROUP_NAME_DESCRIPTION, roleName) : string.Format(READ_WRITE_GROUP_NAME_DESCRIPTION, roleName);
            return new LogiGroupDataPostDTO
            {
                Name = groupName,
                DisplayName = groupName,
                Description = groupDescription,
            };
        }
    }
}
