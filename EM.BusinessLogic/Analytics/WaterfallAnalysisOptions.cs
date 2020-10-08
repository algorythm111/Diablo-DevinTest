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
        public List<Dictionary<int, string>> Securities { get; set; }
        public List<Dictionary<int, string>> Participants { get; set; }
        public List<Dictionary<int, string>> OutcomeScenario { get; set; }
    }
}