using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class MergeTag
    {
        public virtual bool Indexed { get; } = false;

        protected MergeContext Context { get; private set; }
        protected TagValue OverrideValue { get; set; }

        private readonly List<string> keys = new List<string>();

        public MergeTag(MergeContext mergeContext, params string[] keys)
        {
            this.Context = mergeContext;

            this.keys.AddRange(keys);
            if (!this.keys.Any())
            {
                this.keys.Add(GetKeyFromClassName());
            }
        }

        /// <summary>
        /// Resolves tag value.
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        public abstract TagValue Resolve(params string[] parameters);

        public bool MatchesKey(string key)
        {
            return keys.Contains(key, StringComparer.OrdinalIgnoreCase);
        }

        private string GetKeyFromClassName()
        {
            const string suffix = "Tag";
            var key = GetType().Name;
            if (key.EndsWith(suffix))
            {
                key = key.Substring(0, key.Length - suffix.Length);
            }
            return key;
        }
    }
}
