using EM.BusinessLogic.Interfaces;
using EM.DTO.LOGI;
using EM.LogiServices.Group.Interfaces;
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

        public Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, ModifyGroupOptionsDTO addOptions)
        {
            throw new System.NotImplementedException();
        }

        public async Task<LogiAPIResponseDTO<GroupDataPostDTO>> CreatGroup(GroupDataPostDTO data)
        {
            return await this._logiGroupService.CreateGroup(data);
        }


        public Task<LogiAPIResponseDTO> DeleteGroup(string groupId)
        {
            throw new System.NotImplementedException();
        }

        public Task<LogiAPIResponseDTO> DeleteGroupMembers(string GroupId, ModifyGroupOptionsDTO deleteOptions)
        {
            throw new System.NotImplementedException();
        }
    }
}
