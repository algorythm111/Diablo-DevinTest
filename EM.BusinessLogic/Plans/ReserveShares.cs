using System;

namespace EM.BusinessLogic.Plans
{
    public class ReserveShares
    {
        public DateTime AsOfDate { get; set; }
        public decimal Shares { get; set; }
        public string Comment { get; set; }
    }
}
