using EM.BusinessLogic.Companies.Enums;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public abstract class StringTag : MergeTag
    {
        internal string OverrideValue { get; set; }

        public StringTag(MergeContext mergeContext, params string[] keys)
            : base(mergeContext, keys)
        {
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        public string Resolve(params string[] parameters)
        {
            if (OverrideValue != null)
            {
                return OverrideValue;
            }

            return GetValue(parameters);
        }

        /// <summary>
        /// </summary>
        /// <param name="parameters"></param>
        /// <returns></returns>
        /// <exception cref="MissingContextException"></exception>
        /// <exception cref="MissingEntityException"></exception>
        protected abstract string GetValue(params string[] parameters);

    }
}
