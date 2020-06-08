using EM.BusinessLogic.Lookup.Qeries;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Documents.Queries
{
    public interface ILinkedEquityHolderQueryContainer<T>
    {
        Func<IQueryable<LinkedEquityHolderQuery>, IQueryable<T>> EnvelopeSelector { get; }
    }
}
