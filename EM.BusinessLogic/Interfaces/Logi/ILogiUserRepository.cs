using EM.DTO.Logi;
using System;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Logi
{
    public interface ILogiUserRepository
    {
        Task<Guid> GetLogiAccountId(int userId);
        LogiUserDetailDTO GetNameAndEmailOfUser(int userId);
        void UpdateLogiUserMapping(LogiUserMappingDto logiUser, int loggedInUserId);
    }
}
