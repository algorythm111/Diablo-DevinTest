using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using EM.BusinessLogic.CapControls.Interfaces;

namespace EM.BusinessLogic.CapControls
{
    public class ReportRequest : IReportRequest
    {
        public DateTime ReportFromDate { get; set; }
        public DateTime ReportToDate { get; set; }
        public DateTime ExitDate { get; set; }
        public DateTime ClosingDate { get; set; }
        public decimal EnterpriseValue { get; set; }
        public decimal EnterpriseValueFrom { get; set; }
        public decimal EnterpriseValueTo { get; set; }
        public int OutcomeScenarioID { get; set; }
        public List<int> Investors { get; set; }
        public List<int> Securities { get; set; }
        public bool IncludeGrossProceeds { get; set; }
        public bool Summary { get; set; }
        public string IncProfitInterest { get; set; }  // A/Y-All, C-Cash Distribution, S-Stock Distribution, N-None
        public string IncSeedCapital { get; set; } // A/Y-All, C-Seed Capital, S-Safe, N-None
    }
}
