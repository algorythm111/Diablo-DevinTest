
using EM.DTO.Logi;
using System.Net.Http;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface ILogiComposerAPIGroupService
    {
        /// <summary>
        /// Update Composer Group
        /// </summary>
        /// <param name="groupData"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<HttpResponseMessage>> UpdateComposerGroupAsync(LogiComposerGroupDTO groupData);

        /// <summary>
        /// Get Composer Group
        /// </summary>
        /// <param name="groupId"></param>
        /// <returns></returns>
        Task<LogiAPIResponseDTO<LogiComposerGroupDTO>> GetComposerGroup(string groupId);

    }
}
