using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.CapControls
{
    public class PiuExitTableReportDTO
    {
        public string Name { get; set; }
        public decimal PricePerShare { get; set; }
        public int CommonUnits { get; set; }
        public int TimeBasedPIUs { get; set; }
        public int PerformancePIU { get; set; }
        public int SeedCapital { get; set; }
        public int TotalIssued { get; set; }
        public decimal CommonOwnership { get; set; }
        public decimal CommonConvertible { get; set; }
        public decimal OwnershipPerformancePIUs { get; set; }
    }
}
