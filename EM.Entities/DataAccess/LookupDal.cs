using EM.BusinessLogic.Lookup;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Lookups;
using Datadog.Trace.Annotations;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class LookupDal : ILookupDal
    {
        [Trace]
        public Expression<Func<BS__LOOKUP_VALUE, LookupValueDomain>> GetLookupValueSelector()
        {
            return y => y == null ? null : new LookupValueDomain()
            {
                Id = (int)y.LOOKUPID,
                Value = y.VALUE,
                Description = y.DESCRIPTION,
            };
        }
    }
}
