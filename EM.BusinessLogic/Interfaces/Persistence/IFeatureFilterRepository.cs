using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum FeatureFilterKey
    {
        DocumentManagementLookupTable = 1,
        DocumentManagementAccessibleMenus = 2,
        DocumentManagementAccessibleMenusReplaced = 3,
        InvestorViewAccessibleMenus = 6,
        ProfitInterestUnitsAccessibleMenus = 4,
        ParticipantUserGroupingAccessibleMenus = 5,
        FileManagerAccessibleMenus = 7,
        EnableLogiReportingAccessibleMenus = 8,
        SecurityAdminAccessibleMenus = 9,
        RetirementEligibilityRuleAccessibleMenus = 10,
        CustomImport = 11,
        EnableDividendProcessingNextgenAccessibleMenus = 12,
        EnableTransferGrantAccessibleMenus = 13,
        EnhancedAccountingAccessibleMenus = 14,
        EnhancedTerminationAccessibleMenus = 15,
        FungibleSharePoolActivityTrackingAccessibleMenus = 16,
        EnhancedTerminationLookupTable = 17,
    }

    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey);
        List<string> GetFilteredAccessibleMenus(FeatureFilterKey featureFilterKey);
        List<decimal> GetFeatureNotificationTypeIds(decimal featureId);
    }
}