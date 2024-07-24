
using EM.DTO.Logi;
using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface IGroupPostService
    {
        Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroup(GroupDataDTO groupData);

        Task<LogiAPIResponseDTO<GroupDataDTO>> CreateGroupMember(string groupId, ModifyGroupOptionsDTO options);

    }
}
