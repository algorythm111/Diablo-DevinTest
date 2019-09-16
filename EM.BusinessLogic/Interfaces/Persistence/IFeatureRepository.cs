using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFeatureRepository
    {
        IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, int companyId);
        IsFeatureEnabledResult IsFeatureEnabled(string featureCode, int companyId);
        IsFeatureEnabledResult IsFeatureEnabled(int featureId, int companyId);
        IsFeatureEnabledResult IsFeatureEnabled(decimal featureId, int companyId);
    }
}
