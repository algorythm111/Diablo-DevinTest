using EM.BusinessLogic.Lookup;
using System.Collections.Generic;

namespace EM.BusinessLogic.Features.Interface
{
    public interface IFeature
    {
        IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories);
    }

}
