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
        EnableAdvanceCustomReportingAccessibleMenus = 8,
        SecurityAdminAccessibleMenus = 9,
        RetirementEligibilityRuleAccessibleMenus = 10,
        EnableCustomImport = 11
    }

    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey);
        List<string> GetFilteredAccessibleMenus(FeatureFilterKey featureFilterKey);
        List<decimal> GetFeatureNotificationTypeIds(decimal featureId);
    }
}