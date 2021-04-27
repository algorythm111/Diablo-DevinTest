using EM.BusinessLogic.Merge.Abstractions;
using System;
using System.Globalization;

namespace EM.BusinessLogic.Merge.Tags
{
    public class CopyrightYearTag : StringTag
    {
        public CopyrightYearTag(MergeContext mergeContext)
            : base(mergeContext, "CopyrightYear", "CurrentYear") { }

        protected override string GetValue(params string[] parameters)
        {
            var value = DateTime.Now.Year.ToString(CultureInfo.CurrentCulture);
            return value;
        }
    }
}
