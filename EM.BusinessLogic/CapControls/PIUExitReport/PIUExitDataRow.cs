using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.CapControls
{
    public class PIUExitDataRow
    {
        public string Name { get; set; }
        public bool FinancialSponsor { get; set; }
        public double PricePerShare { get; set; }
        public Dictionary<string, double> Common = new Dictionary<string, double>();
        public Dictionary<string, double> Preferred = new Dictionary<string, double>();
        public double TimeBasedPIU { get; set; }
        public Dictionary<string, double> VestTrigger = new Dictionary<string, double>();
        public double PerformancePIU { get; set; }
        public double SeedCapital { get; set; }
        public double TotalIssued { get; set; }
        public double CommonOwnership { get; set; }
        public double CommonWithConvertible { get; set; }
        public Dictionary<string, double> OwnershipAtTrigger = new Dictionary<string, double>();
        public double OwnershipWithPerformancePIU { get; set; }

    }
}
