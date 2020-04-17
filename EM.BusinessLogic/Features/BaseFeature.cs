using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public abstract class BaseFeature : IFeature
    {
        public virtual IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            return categories;
        }
    }
}
