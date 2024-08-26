using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;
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
