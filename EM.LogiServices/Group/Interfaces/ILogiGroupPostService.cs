
using EM.DTO.Logi;
using System;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface ILogiGroupPostService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreateGroup(LogiGroupDataPostDTO groupData);

        Task<LogiAPIResponseDTO<string>> AddGroupMember(Guid GroupId, AddGroupMemberDTO groupData);

    }
}
