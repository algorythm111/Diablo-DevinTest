using EM.BusinessLogic.Features;
using EM.BusinessLogic.Features.Enums;
using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFeatureRepository
    {
        IsFeatureEnabledResult IsFeatureEnabled(FeatureCode featureCode, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(string featureCode, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(int featureId, decimal companyId);
        IsFeatureEnabledResult IsFeatureEnabled(decimal featureId, decimal companyId);
        IList<IsFeatureEnabledResult> GetEnabledFeatures(int companyId);
        void EnableFeatureForCompany(FeatureCode featureCode, decimal companyId);
        bool IsNotificationAutomationEnabled(decimal entityCompanyId);
    }
}
