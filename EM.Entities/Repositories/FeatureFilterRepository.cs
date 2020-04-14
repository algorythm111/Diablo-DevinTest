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

        public FeatureFilterRepository(IOracleContext oracleContext)
        {
            _oracleContext = oracleContext;
        }

        public List<string> GetFilteredLookupTableCategories()
        {
            return _oracleContext.FEATURE_FILTERS.Where(f => f.KEY == "DocumentManagementLookupTable")
                .Join(_oracleContext.BS__LOOKUP_CATEGORIES,
                    f => f.REFERENCEID,
                    l => l.LOOKUPCATEGORYID,
                    (f, l) => l.LOOKUPCATEGORY)
                .ToList();
        }
    }
}
