
using EM.DTO.LOGI;
using System.Threading.Tasks;

namespace EM.LogiServices.Group.Interfaces
{
    public interface ILogiGroupPostService
    {
        Task<LogiAPIResponseDTO<GroupDataPostDTO>> CreateGroup(GroupDataPostDTO groupData);

    }
}
