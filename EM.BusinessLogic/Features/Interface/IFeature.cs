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
        IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories);
    }

    public class DocumentManagementFeature : IFeature
    {
        private readonly IFeatureRepository _featureRepository;
        private readonly IFeatureFilterRepository _featureFilterRepository;

        public DocumentManagementFeature(IFeatureRepository featureRepository, IFeatureFilterRepository featureFilterRepository)
        {
            _featureRepository = featureRepository;
            _featureFilterRepository = featureFilterRepository;
        }

        public IEnumerable<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IEnumerable<LookupCategoryDomain> categories)
        {
            IsFeatureEnabledResult featureResult = _featureRepository.IsFeatureEnabled(Enums.FeatureCode.DocumentManagement, companyId);
            if (featureResult.Enabled)
            {
                return categories;
            }

            var filteredLookupTableCategories = new HashSet<string>(_featureFilterRepository.GetFilteredLookupTableCategories("DocumentManagementLookupTable"));
            return categories.Where(c => !filteredLookupTableCategories.Contains(c.Category));
        }
    }
}
