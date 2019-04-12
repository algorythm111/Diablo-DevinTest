using EM.BusinessLogic.ESPP;
using System.Collections.Generic;
using EM.BusinessLogic.Interfaces.Results;



namespace EM.BusinessLogic.Interfaces.Persistence
{
    public interface IESPPLookupRepository
    {
        ESPPLookupCategories GetLookupCategories();
        List<ESPPLookup> GetLookupbyCategoryId(int companyId, int categoryId);
        ESPPLookup GetLookup( int lookupId);
        ISaveResult SaveLookup(int userId, ESPPLookup lookup);
        ISaveResult DeleteLookup(int companyId, int lookupId);
    }
}
