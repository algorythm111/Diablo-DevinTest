using System.Collections.Generic;

namespace EM.BusinessLogic.Awards
{
    public class VestingTemplateOption
    {
        public VestingTemplateOption()
        {
            Units = new Dictionary<string, string>();
            Frequencies = new Dictionary<string, string>();
        }
        public Dictionary<string, string> Units { get; set; }
        public Dictionary<string, string> Frequencies { get; set; }
    }
}