namespace EM.DTO.Analytics
{
    public class EquityDetailDTO
    {
        public decimal StartEquity { get; set; }
        public decimal EndEquity { get; set; }
        public decimal Range { get; set; }
        public bool EndLimitRequired { get; set; }
    }
}
