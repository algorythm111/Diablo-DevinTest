using System;

namespace EM.DTO.Securities
{
    public class RepurchaseDTO
    {
        public DateTime RepurchaseDate { get; set; }
        public decimal SharesToRepurchase { get; set; }
        public decimal RepurchasePrice { get; set; }
    }
}
