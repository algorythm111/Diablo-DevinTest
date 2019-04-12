using System.Collections.Generic;
using EM.BusinessLogic.Users;

namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveUserAccountResult<T> : ISaveResult
    {
        List<UserAccount> UserAccountResults { get; set; }
        List<T> UserAccountDtos { get; set; }
    }
}