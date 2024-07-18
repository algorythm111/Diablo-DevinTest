
using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        ISaveResult CreatGroup(GroupDataDTO data);

        ISaveResult AddGroupMembers(string GroupId, ModifyGroupOptionsDTO addOptions);

        ISaveResult DeleteGroupMembers(string GroupId, ModifyGroupOptionsDTO deleteOptions);

        ISaveResult DeleteGroup(string groupId);

    }
}
