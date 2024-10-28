using EM.BusinessLogic.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Awards
{
    public class AwardPlan 
    {
        public decimal Id { get; set; }
        public string Name { get; set; }
        public string EnablePiu { get; set; }
        public bool HasRules { get; set; }
        public string PerfRoundingRule { get; set; }
        public string VestRoundingRule { get; set; }
    }
}