using System.Collections.Generic;

namespace EM.BusinessLogic.Merge
{
    public class MergeTagInfo
    {
        public string Name { get; set; }
        public bool Indexed { get; set; }
        public TagGroup TagGroup { get; set; }
        public string TagGroupDescription { get; set; }
        public IList<string> Keys { get; set; }
    }
}
