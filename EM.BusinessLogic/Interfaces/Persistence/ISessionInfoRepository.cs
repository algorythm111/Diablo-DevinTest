using EM.BusinessLogic.Interfaces.Results;
using EM.BusinessLogic.Users;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISessionInfoRepository
    {
        void SetSession(SessionValues sessionValues);

        Task<ISaveResult> UpdateDbEMSessionObjectAttributes(IList<KeyValuePair<string, object>> attributes, int sessionId);
    }
}