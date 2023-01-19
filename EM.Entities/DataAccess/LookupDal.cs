using EM.BusinessLogic.Lookup;
using EM.Entities.DataAccess.Interfaces;
using EM.Entities.Lookups;
using NewRelic.Api.Agent;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess
{
    public class LookupDal : ILookupDal
    {
        [Transaction]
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
