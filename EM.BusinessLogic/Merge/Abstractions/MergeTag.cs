using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Abstractions
{
    public abstract class MergeTag
    {
        public virtual bool Indexed { get; } = false;

        protected MergeContext Context { get; private set; }
        public List<string> Keys { get; private set; } = new List<string>();

        public MergeTag(MergeContext mergeContext, params string[] keys)
        {
            this.Context = mergeContext;

            this.Keys.AddRange(keys);
            if (!this.Keys.Any())
            {
                this.Keys.Add(GetKeyFromClassName());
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
            return Keys.Contains(key, StringComparer.OrdinalIgnoreCase);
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
