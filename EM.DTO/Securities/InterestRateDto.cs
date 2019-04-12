using System;

namespace EM.DTO.Securities
{
    public class InterestRateDto
    {
        public DateTime From { get; set; }
        public decimal Rate { get; set; }
        public decimal SecurityId { get; set; }
        public DateTime To { get; set; }
    }
}