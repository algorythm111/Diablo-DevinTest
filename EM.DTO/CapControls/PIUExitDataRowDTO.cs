using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class PIUExitDataRowDTO
    {
        public string Name { get; set; }
        public bool FinancialSponsor { get; set; }
        public double PricePerShare { get; set; }
        public Dictionary<string, double> Common;
        public Dictionary<string, double> Preferred;
        public double TimeBasedPIU { get; set; }
        public Dictionary<string, double> VestTrigger;
        public double PerformancePIU { get; set; }
        public double SeedCapital { get; set; }
        public double TotalIssued { get; set; }
        public double CommonOwnership { get; set; }
        public double CommonWithConvertible { get; set; }
        public Dictionary<string, double> OwnershipAtTrigger;
        public double OwnershipWithPerformancePIU { get; set; }
    }
}
