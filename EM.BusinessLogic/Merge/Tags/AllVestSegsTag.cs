using System;
using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge.Tags
{
    public class AllVestSegsTag : MergeTag
    {
        public AllVestSegsTag(MergeContext mergeContext)
            : base(mergeContext) { }

        public override TagClass TagClass => TagClass.Award;

        protected override string GetValue(params string[] parameters)
        {
            var vestingSchedule = Context.Award.Value.VestingSchedules
                .OrderByDescending(x => x.VestingStart)
                .FirstOrDefault(x => x.VestingStart <= DateTime.Now);

            var lines = vestingSchedule?.VestingSegments
                .Select(x => $"{Format(x.VestDate)}\t{FormatNumber(x.Shares)}");

            if (lines != null)
            {
                var result = new List<string>() { "Date\t\tShares Vested" };
                result.AddRange(lines);
                return string.Join(Environment.NewLine, result);
            }

            return null;
        }
    }
}
