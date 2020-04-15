using EM.BusinessLogic.Interfaces.Persistence;
using EM.Utilities;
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
        private static Lazy<Dictionary<FeatureFilterKey, string>> _filterKeyLookup = new LazyEnumNameLookup<FeatureFilterKey>();

        public FeatureFilterRepository(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public List<string> GetFilteredLookupTableCategories(FeatureFilterKey filterKey)
        {
            return _oracleContext.FEATURE_FILTERS.Where(f => f.KEY == _filterKeyLookup.Value[filterKey])
                .Join(_oracleContext.BS__LOOKUP_CATEGORIES,
                    f => f.REFERENCEID,
                    l => l.LOOKUPCATEGORYID,
                    (f, l) => l.LOOKUPCATEGORY)
                .ToList();
        }
    }
}
