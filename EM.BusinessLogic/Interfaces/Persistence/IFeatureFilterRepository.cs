using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum FeatureFilterKey
    {
        DocumentManagementLookupTable = 1,
        DocumentManagementAccessibleMenus = 2,
    }

    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey);
        List<string> GetFilteredAccessibleMenus(FeatureFilterKey featureFilterKey);
    }
}