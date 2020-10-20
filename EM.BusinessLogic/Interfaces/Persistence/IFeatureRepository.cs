using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFeatureRepository
    {
        IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(string featureCode, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(int featureId, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(decimal featureId, decimal companyId);
        void EnableFeatureForCompany(FeatureCode documentManagement, decimal companyId);
    }
}
