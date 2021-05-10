using EM.BusinessLogic.Merge.Abstractions;
using System;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AnnualSumSegsTag : StringTag
    {
        public AnnualSumSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagGroup TagGroup => TagGroup.Award;
        
        protected override string GetValue(params string[] parameters)
        {
            var lines = Context.Award.Value.VestingSchedules
                .SelectMany(x => x.VestingSegments)
                .GroupBy(x => x.VestDate.Year)
                .Select(x => $"{Shares(x.Sum(a => a.Shares))} vested in {x.Key}");

            return string.Join(Environment.NewLine, lines);
        }

        private string Shares(decimal x) => x > 1 ? $"{x} shares" : $"{x} share";
    }
}
