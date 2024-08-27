using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
using NewRelic.Api.Agent;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiGroupService : ILogiGroupService
    {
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

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData)
        {
            return await this._logiGroupService.AddGroupMember(GroupId, groupData);
        }

        /// <inheritdoc cref="ILogiGroupService.SyncRoleToGroupAsync"/>
        [Transaction]
        public async Task<ISaveResult> SyncRoleToGroupAsync(int userId)
        {
            var allActiveStandardRoles = await _logiGroupRepo.GetAllActiveStandardRoleAsync();
            var allLogiGroups = await _logiGroupRepo.GetAllLogiGroupAsync();

            var allEmRoles = allActiveStandardRoles.Select(s => s.RoleId);
            var logiGroupToDelete = allLogiGroups.Where(c => !allEmRoles.Contains(c.RoleId));
            foreach (var logiGroup in logiGroupToDelete)
            {

            }

            ISaveResult response = await CreateLogiGroup(userId, allActiveStandardRoles, allLogiGroups);
            return response;
        }

        private async Task<ISaveResult> CreateLogiGroup(int userId, IList<EmRoleResult> allActiveStandardRoles, IList<LogiGroupResult> allLogiGroups)
        {
            var alreadyCreatedLogiGroups = allLogiGroups.Select(s => s.RoleId).Distinct();
            var logiGroupToPersist = new List<LogiGroupToCreate>();
            var logiGroupToCreate = allActiveStandardRoles.Where(c => !alreadyCreatedLogiGroups.Contains(c.RoleId));
            foreach (var logiGroup in logiGroupToCreate)
            {
                var createdGroupResponse = await _logiGroupService.CreateGroup(new LogiGroupDataPostDTO());
                if (createdGroupResponse?.IsSuccess ?? false)
                {
                    logiGroupToPersist.Add(new LogiGroupToCreate
                    {
                        RoleId = logiGroup.RoleId,
                        GroupId = Guid.NewGuid()
                    });
                }
            }
            var response = await _logiGroupRepo.SaveLogiGroupsAsync(logiGroupToPersist, userId);
            return response;
        }

        public async Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId)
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
    }
}
