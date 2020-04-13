using EM.BusinessLogic.Features.Interface;
using EM.BusinessLogic.Interfaces.Persistence;
using EM.BusinessLogic.Lookup;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Features
{
    public class FeatureService : IFeatureService
    {
        private readonly IFeatureRepository _featureRepository;

        public FeatureService(IFeatureRepository featureRepository)
        {
            _featureRepository = featureRepository;
        }

        public IList<LookupCategoryDomain> FilterLookupTableCategories(int companyId, IList<LookupCategoryDomain> categories)
        {
            IsFeatureEnabledResult featureResult = _featureRepository.IsFeatureEnabled(Enums.FeatureCode.DocumentManagement, companyId);
            if (featureResult.Enabled)
            {
                return categories;
            }

            return categories.Where(c => c.Category != "Distribution Group").ToList();
        }
    }
}
