using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EM.DTO.Analytics
{
    public class WaterfallAnalysisOptionsDTO
    {
        public List<KeyValuePair<string, string>> Securities { get; set; }
        public List<KeyValuePair<int, string>> Participants { get; set; }
        public List<KeyValuePair<int, string>> OutcomeScenarios { get; set; }
    }
}