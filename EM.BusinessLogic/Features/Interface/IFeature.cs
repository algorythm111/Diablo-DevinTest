using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features.Interface
{
    public interface IFeature
    {
        IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(IEnumerable<LookupCategoryDomain> categories);
    }

    public class DocumentManagementFeature : IFeature
    {
        public DocumentManagementFeature()
        {

        }

        public IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(IEnumerable<LookupCategoryDomain> categories)
        {
            return categories.Where(c => c.Category != "Distribution Group");
        }
    }
}
