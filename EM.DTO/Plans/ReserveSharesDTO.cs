using System;

namespace EM.DTO.Plans
{
    public class ReserveSharesDTO
    {
        public DateTime AsOfDate { get; set; }
        public decimal Shares { get; set; }
        public string Comment { get; set; }
    }
}
