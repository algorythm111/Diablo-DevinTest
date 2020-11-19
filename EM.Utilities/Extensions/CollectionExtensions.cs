using System.Collections.Generic;
using NewRelic.Api.Agent;

namespace EM.Utilities.Extensions
{
    public static class CollectionExtensions
    {
        [Transaction]
        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> enumerable)
        {
            foreach (var cur in enumerable)
            {
                collection.Add(cur);
            }
        }
    }
}
