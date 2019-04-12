using EM.BusinessLogic.Users;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface ISessionInfoRepository
    {
        void SetSession(SessionValues sessionValues);
    }
}