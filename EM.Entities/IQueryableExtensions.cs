using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using Datadog.Trace.Annotations;
using System.Security.Cryptography.X509Certificates;

namespace EM.Entities
{
    internal static class IQueryableExtension
    {

        [Trace]
        public static IQueryable<TResult> FullOuterJoin<TOuter, TInner, TKey, TResult>(this IQueryable<TOuter> outer,
            IQueryable<TInner> inner,
            Expression<Func<TOuter, TKey>> outerKey,
            Expression<Func<TInner, TKey>> innerKey,
            Expression<Func<TOuter, TInner, TResult>> resultSelector)
        {
            return outer.LeftJoin(inner, outerKey, innerKey, resultSelector)
               .Union(inner.LeftJoin(outer, innerKey, outerKey, (i, o) => resultSelector.Invoke(o, i)));
        }
    }
}
