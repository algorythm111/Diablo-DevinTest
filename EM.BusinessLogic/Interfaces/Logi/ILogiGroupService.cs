using EM.DTO.Logi;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data);

        Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions);

        Task<LogiAPIResponseDTO<string>> DeleteGroupMembers(string groupId, LogiModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO<string>> DeleteGroup(string groupId);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData);
    }
}
