using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace EM.BusinessLogic.Analytics
{
    public class WaterfallAnalysisOptions : BaseEntity
    {
        public List<KeyValuePair<string, string>> Securities { get; set; }
        public List<KeyValuePair<int, string>> Participants { get; set; }
        public List<KeyValuePair<int, string>> OutcomeScenarios { get; set; }
    }
}