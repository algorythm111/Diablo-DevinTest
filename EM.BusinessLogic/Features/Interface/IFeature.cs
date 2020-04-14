using EM.BusinessLogic.Interfaces.Persistence;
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
        private readonly IFeatureFilterRepository _featureFilterRepository;

        public DocumentManagementFeature(IFeatureFilterRepository featureFilterRepository)
        {
            _featureFilterRepository = featureFilterRepository;
        }

        public IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(IEnumerable<LookupCategoryDomain> categories)
        {
            var filteredLookupTableCategories = new HashSet<string>(_featureFilterRepository.GetFilteredLookupTableCategories());
            return categories.Where(c => !filteredLookupTableCategories.Contains(c.Category));
        }
    }
}
