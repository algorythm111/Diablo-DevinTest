using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EM.DTO.Analytics
{
    public class WaterfallAnalysisOptionsDTO
    {
        public List<Dictionary<int, string>> Securities { get; set; }
        public List<Dictionary<int, string>> Participants { get; set; }
        public List<Dictionary<int, string>> OutcomeScenario { get; set; }
    }
}