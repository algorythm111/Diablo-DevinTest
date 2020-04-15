using System.Collections.Generic;

namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IFeatureFilterRepository
    {
        List<string> GetFilteredLookupTableCategories(string filterKey);
    }
}