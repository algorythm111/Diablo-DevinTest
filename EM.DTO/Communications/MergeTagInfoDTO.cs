using System.Collections.Generic;

namespace EM.DTO.Communications
{
    public class MergeTagInfoDTO
    {
        public string Name { get; set; }
        public bool Indexed { get; set; }
        public string TagGroup { get; set; }
        public string TagGroupDescription { get; set; }
        public IList<string> Keys { get; set; }
    }
}
