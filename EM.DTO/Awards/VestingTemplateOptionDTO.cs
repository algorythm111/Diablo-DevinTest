using System.Collections.Generic;

namespace EM.DTO.Awards
{
    public class VestingTemplateOptionDTO
    {
        public VestingTemplateOptionDTO()
        {
            Units = new Dictionary<string, string>();
            Frequencies = new Dictionary<string, string>();
        }
        public Dictionary<string, string> Units { get; set; }
        public Dictionary<string, string> Frequencies { get; set; }
    }
}