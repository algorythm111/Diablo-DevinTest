using EM.BusinessLogic.Interfaces.Logi;
using EM.DTO.Logi;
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

        public Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions)
        {
            throw new System.NotImplementedException();
        }

        public async Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data)
        {
            return await this._logiGroupService.CreateGroup(data);
        }


        public Task<LogiAPIResponseDTO> DeleteGroup(string groupId)
        {
            throw new System.NotImplementedException();
        }

        public Task<LogiAPIResponseDTO> DeleteGroupMembers(string GroupId, LogiModifyGroupOptionsDTO deleteOptions)
        {
            throw new System.NotImplementedException();
        }
    }
}
