using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Services.Logi

{
    public class LogiGroupService : ILogiGroupService
    {
        private readonly ILogiGroupPostService _logiGroupService;

        public LogiGroupService(ILogiGroupPostService groupService)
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

        public async Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData)
        {
            return await this._logiGroupService.AddGroupMember(GroupId, groupData);
        }


        public async Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId)
        {
            return await this._logiGroupService.DeleteGroup(groupId);
        }

        public async Task<LogiAPIResponseDTO<string>> DeleteGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            return await this._logiGroupService.RemoveGroupMembers(groupId, deleteOptions);
        }
    }
}
