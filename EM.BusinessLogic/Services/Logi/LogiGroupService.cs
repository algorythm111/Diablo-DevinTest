using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiGroupService : ILogiGroupService
    {
        private readonly ILogiApiGroupService _logiGroupService;

        public LogiGroupService(ILogiApiGroupService groupService)
        {
            this._logiGroupService = groupService;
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
    }
}
