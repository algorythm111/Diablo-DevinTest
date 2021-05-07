using System.Collections.Generic;
using System.Linq;

namespace EM.BusinessLogic.Merge
{
    public class MergeTagInfo
    {
        public TagGroup Group { get; set; }
        public IList<string> Keys { get; set; }

        public MergeTagInfo(TagGroup group, IEnumerable<string> keys)
        {
            Group = group;
            Keys = keys.ToList();
        }
    }
}
