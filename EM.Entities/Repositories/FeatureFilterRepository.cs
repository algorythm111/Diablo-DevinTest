using EM.BusinessLogic.Interfaces.Persistence;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.Entities.Repositories
{
    public class FeatureFilterRepository : IFeatureFilterRepository
    {
        private readonly IOracleContext _oracleContext;
        private static Lazy<Dictionary<FeatureFilterKey, string>> filterKeyLookup = new Lazy<Dictionary<FeatureFilterKey, string>>(() => Enum.GetValues(typeof(FeatureFilterKey))
            .OfType<FeatureFilterKey>()
            .ToDictionary(f => f, f => Enum.GetName(typeof(FeatureFilterKey), f)));

        public FeatureFilterRepository(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey)
        {
            return _oracleContext.FEATURE_FILTERS.Where(f => f.KEY == filterKeyLookup.Value[filterKey])
                .Join(_oracleContext.BS__LOOKUP_CATEGORIES,
                    f => f.REFERENCEID,
                    l => l.LOOKUPCATEGORYID,
                    (f, l) => l.LOOKUPCATEGORY)
                .ToList();
        }
    }
}
