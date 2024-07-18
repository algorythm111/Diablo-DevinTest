
using EM.DTO.Logi;
using EM.LogiServices.Common;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface IGroupPostService
    {
        Task<Response<GroupDataDTO>> CreateGroup(GroupDataDTO groupData);

        Task<Response<GroupDataDTO>> CreateGroupMember(string groupId, ModifyGroupOptionsDTO options);

    }
}
