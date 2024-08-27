using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using NewRelic.Api.Agent;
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
        public async Task<ISaveResult> SyncRoleToGroupAsync()
        {
            //var result = new SaveResult();
            var allActiveStandardRoles = await _logiGroupRepo.GetAllActiveStandardRoleAsync();
            var allLogiGroups = await _logiGroupRepo.GetAllLogiGroupAsync();

            await _logiGroupRepo.SaveLogiGroupsAsync();
            await _logiGroupService.CreateGroup(new LogiGroupDataPostDTO());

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
