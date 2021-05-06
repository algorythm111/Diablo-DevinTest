using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Communications
{
    public class MergeTagInfoDTO
    {
        public string Name { get; set; }
        public bool Indexed { get; set; }
        public string TagClass { get; set; }
        public string TagClassDescription { get; set; }
        public IList<string> Keys { get; set; }
    }
}
