using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public enum FeatureFilterKey
    {
        DocumentManagementLookupTable = 1
    }

    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey);
    }
}