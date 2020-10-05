using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Analytics
{
    public class EquityDetail : BaseEntity
    {
        public decimal StartEquity { get; set; }
        public decimal EndEquity { get; set; }
        public decimal Range { get; set; }
        public bool EndLimitRequired { get; set; }
    }
}
