using System;
using System.Linq.Expressions;
using EM.BusinessLogic.Lookup;
using EM.Entities.Lookups;

namespace EM.Entities.DataAccess
{
    public class LookupDal
    {
        public static Expression<Func<BS__LOOKUP_VALUE, LookupValueDomain>> LookupValueSelector =
            y => y == null ? null : new LookupValueDomain()
            {
                Id = (int)y.LOOKUPID,
                Value = y.VALUE,
                Description = y.DESCRIPTION,
            };
    }
}
