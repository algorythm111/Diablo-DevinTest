using LinqKit;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using NewRelic.Api.Agent;

namespace EM.Entities
{
    internal static class IQueryableExtension
    {

        [Transaction]
        public static IQueryable<TResult> FullOuterJoin<TOuter, TInner, TKey, TResult>(this IQueryable<TOuter> outer,
            IQueryable<TInner> inner,
            Expression<Func<TOuter, TKey>> outerKey,
            Expression<Func<TInner, TKey>> innerKey,
            Expression<Func<TOuter, TInner, TResult>> resultSelector)
        {
            return outer.GroupJoin(inner, outerKey, innerKey, (x1, x2) => resultSelector.Invoke(x1, x2.FirstOrDefault()))
                .Union(inner.GroupJoin(outer, innerKey, outerKey, (x1, x2) => resultSelector.Invoke(x2.FirstOrDefault(), x1)));
        }
    }
}
