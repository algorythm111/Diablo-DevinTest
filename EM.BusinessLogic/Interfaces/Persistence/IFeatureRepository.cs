using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;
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
        IList<IsFeatureEnabledResult> GetEnabledFeatures(int companyId);
        void EnableFeatureForCompany(FeatureCode featureCode, decimal companyId);
        Task<List<FeatureCode>> GetEnabledFeatureCodes(int companyId, CancellationToken token = default);
        bool IsNotificationAutomationEnabled(decimal entityCompanyId);

        /// <summary>
        /// Checks if Multi-currency is enabled for a company, respecting the feature flag and company setting.
        /// </summary>
        /// <param name="companyId">An ID of a company whose settings to test.</param>
        /// <returns>True when the <see cref="FeatureCode.EnableForeignExchangeRate"/> flag is on, 
        /// and the multi-currency company setting is on, and at least one currency is added to 
        /// company settings, False otherwise.</returns>
        bool IsMulticurrencyEnabled(int companyId);

        /// <summary>
        /// Checks if Advanced Custom Reporting via Symphony is enabled or not.
        /// </summary>
        /// <param name="companyId"></param>
        /// <returns>True if enabled, false if disabled</returns>
        bool IsAdvancedCustomReportingEnabled(int companyId);
    }
}
