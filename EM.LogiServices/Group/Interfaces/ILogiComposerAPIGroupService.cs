
using EM.DTO.Logi;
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
        Task<LogiAPIResponseDTO<LogiComposerGroupDTO>> UpdateComposerGroup(LogiComposerGroupDTO groupData);
    }
}
