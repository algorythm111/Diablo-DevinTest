using EM.BusinessLogic.Merge.Abstractions;
using System.Collections.Generic;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class CachedTag : StringTag
    {
        private readonly IDictionary<string[], string> cache =
            new Dictionary<string[], string>(new StringArrayEqualityComparer());

        public CachedTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected abstract string GetCacheValue(params string[] parameters);

        protected override string GetValue(params string[] parameters)
        {
            if (cache.TryGetValue(parameters, out string cached))
            {
                return cached;
            }

            var value = GetCacheValue(parameters);
            cache[parameters] = value;
            return value;
        }

        private class StringArrayEqualityComparer : IEqualityComparer<string[]>
        {
            public bool Equals(string[] x, string[] y)
            {
                if (x.Length != y.Length)
                {
                    return false;
                }
                for (int i = 0; i < x.Length; i++)
                {
                    if (x[i] != y[i])
                    {
                        return false;
                    }
                }
                return true;
            }

            public int GetHashCode(string[] obj)
            {
                int prime = 31;
                int result = 1;
                foreach (var s in obj)
                {
                    result = result * prime + s.GetHashCode();
                }
                return result;
            }
        }
    }
}
