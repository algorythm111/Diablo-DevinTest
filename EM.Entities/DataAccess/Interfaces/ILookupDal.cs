using EM.BusinessLogic.Lookup;
using EM.Entities.Lookups;
using System;
using System.Linq.Expressions;

namespace EM.Entities.DataAccess.Interfaces
{
    public interface ILookupDal
    {
        Expression<Func<BS__LOOKUP_VALUE, LookupValueDomain>> GetLookupValueSelector();
    }
}