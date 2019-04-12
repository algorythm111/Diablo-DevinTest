using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;

namespace EM.Entities.Results
{
    public class SaveUserAccountResult<T> : SaveResult, ISaveUserAccountResult<T>
    {
        public List<UserAccount> UserAccountResults { get; set; }
        public List<T> UserAccountDtos { get; set; }
    }
}