using System;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AnnualSumSegsTag : MergeTag
    {
        public AnnualSumSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            static string shares(decimal x) => x > 1 ? $"{x} shares" : $"{x} share";

            var lines = Context.Award.Value.VestingSchedules
                .SelectMany(x => x.VestingSegments)
                .GroupBy(x => x.VestDate.Year)
                .Select(x => $"{shares(x.Sum(a => a.Shares))} vested in {x.Key}");

            return string.Join(Environment.NewLine, lines);
        }
    }
}
