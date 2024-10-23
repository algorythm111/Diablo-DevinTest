using System.Collections.Generic;
using Datadog.Trace.Annotations;

namespace EM.Utilities.Extensions
{
    public static class CollectionExtensions
    {
        [Trace]
        public static void AddRange<T>(this ICollection<T> collection, IEnumerable<T> enumerable)
        {
            foreach (var cur in enumerable)
            {
                collection.Add(cur);
            }
        }
    }
}
