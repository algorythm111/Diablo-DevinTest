using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Merge
{
    public class MergeTagInfo
    {
        public string Name { get; set; }
        public bool Indexed { get; set; }
        public TagClass TagClass { get; set; }
        public string TagClassDescription { get; set; }
        public IList<string> Keys { get; set; }
    }
}
