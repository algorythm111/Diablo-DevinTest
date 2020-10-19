using EM.BusinessLogic.Analytics;

namespace EM.BusinessLogic.Interfaces.Validation
{
    public interface IAnalyticsValidationRepository
    {
        bool IsUniqueCarveOutName(ManagementCarveOut carveOut);
    }
}