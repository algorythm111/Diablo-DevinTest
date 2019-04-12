using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.BusinessLogic.Dividends
{
    public class DEVestingSegment
    {
        public decimal Seg { get; set; }
        public decimal Shares { get; set; }
        public string Frequency { get; set; }
        public DateTime VestDate { get; set; }
        public decimal SharesFixed { get; set; }
        public bool IsShareEditable { get; set; }
    }
}
