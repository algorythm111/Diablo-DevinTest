using System.Linq;
using EM.Entities.Enums;
using EM.Entities.Lookups;
using Datadog.Trace.Annotations;

namespace EM.Entities.Helpers
{
    public class ReverseLookup
    {
        private readonly IOracleContext _context;

        public ReverseLookup()
        {
            
        }
        public ReverseLookup(IOracleContext databaseContext)
        {
            _context = databaseContext;
        }

        [Trace]
        public IQueryable<BS__LOOKUP_VALUE> LookupUsingValue(string lookupValueDesc, LookupCategory lookupCategory, bool useValue, int companyId = 0)
        {
            var lookupCategoryTransaltor = new LookUpCategoryTranslator();
            var lookupCategoryId = lookupCategoryTransaltor.translateLookUpCategory(lookupCategory);
            if (CompanyRequired(lookupCategoryId))
            {
                if (useValue)
                {
                    return _context.BS__LOOKUP_VALUES.Where(x => x.VALUE == lookupValueDesc && x.LOOKUPCATEGORYID == lookupCategoryId && x.COMPANYID == companyId);
                }
                return _context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == lookupValueDesc && x.LOOKUPCATEGORYID == lookupCategoryId && x.COMPANYID == companyId);
            }
            if (useValue)
            {
                return _context.BS__LOOKUP_VALUES.Where(x => x.VALUE == lookupValueDesc && x.LOOKUPCATEGORYID == lookupCategoryId);
            }
            return _context.BS__LOOKUP_VALUES.Where(x => x.DESCRIPTION == lookupValueDesc && x.LOOKUPCATEGORYID == lookupCategoryId);
        }

        [Trace]
        private bool CompanyRequired(int lookupCategoryId)
        {
            var companyRequired =
                _context.BS__LOOKUP_CATEGORIES.Where(x => x.LOOKUPCATEGORYID == lookupCategoryId)
                    .Select(x => x.COMPANYSPECIFICFLAG)
                    .FirstOrDefault() == "Y";
            return companyRequired;
        }
    }
}
