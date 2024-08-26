using EM.BusinessLogic.Interfaces.Results;
using EM.DTO.Logi;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiGroupService
    {
        Task<LogiAPIResponseDTO<LogiGroupDataPostDTO>> CreatGroup(LogiGroupDataPostDTO data);

        Task<LogiAPIResponseDTO> AddGroupMembers(string GroupId, LogiModifyGroupOptionsDTO addOptions);

        Task<LogiAPIResponseDTO> DeleteGroupMembers(string GroupId, LogiModifyGroupOptionsDTO deleteOptions);

        Task<LogiAPIResponseDTO> DeleteGroup(string groupId);

        /// <summary>
        /// Sync EM Role(s) with Logi Group(s).
        /// </summary>
        /// <returns>ISaveResult</returns>
        Task<ISaveResult> SyncRoleToGroupAsync();
    }
}
