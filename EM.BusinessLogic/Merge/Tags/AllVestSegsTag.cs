using System;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AllVestSegsTag : MergeTag
    {
        public AllVestSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        protected override string GetValue(params string[] parameters)
        {
            static string shares(decimal x) => x > 1 ? $"{x} shares" : $"{x} share";

            var lines = Context.Award.Value.VestingSchedules.Select(x =>
            {
                var s = $"{shares(x.Shares)} vested as of {Format(x.VestingStart)}";
                var t = x.VestingSegments.Select(s => $"\t#{s.SegmentNumber}\t{shares(s.Shares)}\t{Format(s.VestDate)}");
                return s + Environment.NewLine + string.Join(Environment.NewLine, t);
            });

            return string.Join(Environment.NewLine + Environment.NewLine, lines);
        }
    }
}
