
using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<GroupDataPostDTO>> CreatGroup(GroupDataPostDTO data);

        Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, ModifyGroupOptionsDTO addOptions);

        Task<LogiAPIResponseDTO> DeleteGroupMembers(string GroupId, ModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO> DeleteGroup(string groupId);

    }
}
