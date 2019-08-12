using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EM.DTO.Dividend
{
    public class DEVestingSegmentDTO
    {
        public decimal Seg { get; set; }
        public decimal Shares { get; set; }
        public decimal CashDeu { get; set; }
        public decimal CashDeuInterest { get; set; }
        public decimal CashDeuCancelled { get; set; }
        public string Frequency { get; set; }
        public DateTime VestDate { get; set; }
        public decimal SharesFixed { get; set; }
        public bool IsShareEditable { get; set; }
        public bool IsCashDeuEditable { get; set; }
        public string DivEquiv { get; set; }
    }
}
