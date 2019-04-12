using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class ExpectedLifeVestingScheduleDTO
    {
        public Decimal VestingYears { get; set; }
        public decimal ExpectedLife { get; set; }
        public DateTime AsOfDate { get; set; }
    }
}
