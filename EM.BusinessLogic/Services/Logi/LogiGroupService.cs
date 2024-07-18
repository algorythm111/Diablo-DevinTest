using EM.BusinessLogic.Interfaces.Logi;
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using EM.LogiServices.Group.Interfaces;

namespace EM.BusinessLogic.Services.Logi
{
    public class LogiGroupService : ILogiGroupService
    {
        private readonly IGroupPostService _groupService;

        LogiGroupService(IGroupPostService groupService) {
            this._groupService = groupService;
        }

        public ISaveResult AddGroupMembers(string GroupId, ModifyGroupOptionsDTO addOptions)
        {
            throw new System.NotImplementedException();
        }

        public ISaveResult CreatGroup(GroupDataDTO data)
        {
            throw new System.NotImplementedException();
        }

        public ISaveResult DeleteGroup(string groupId)
        {
            throw new System.NotImplementedException();
        }

        public ISaveResult DeleteGroupMembers(string GroupId, ModifyGroupOptionsDTO deleteOptions)
        {
            throw new System.NotImplementedException();
        }
    }
}
