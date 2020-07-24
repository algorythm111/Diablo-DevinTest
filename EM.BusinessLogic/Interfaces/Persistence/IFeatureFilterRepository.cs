using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum FeatureFilterKey
    {
        DocumentManagementLookupTable = 1,
        DocumentManagementAccessibleMenus = 2,
        DocumentManagementAccessibleMenusReplaced = 3,
        ProfitInterestUnitsAccessibleMenus = 4,
        InvestorViewAccessibleMenus = 5,
        InvestorViewLookupTable = 6
    }

    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey);
        List<string> GetFilteredAccessibleMenus(FeatureFilterKey featureFilterKey);
    }
}