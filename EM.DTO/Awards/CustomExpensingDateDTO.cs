using System;

namespace EM.DTO.Awards
{
    public class CustomExpensingDateDTO
    {
        public int AwarId { get; set; }
        public int CompanyId { get; set; }
        public DateTime AmortizationStartDate { get; set; }
        public DateTime AmortizationEndDate { get; set; }        
        public decimal? SharesToExpense { get; set; }
        public decimal? ForfeiturePercentage { get; set; }
        public decimal? Evf { get; set; }
    }
}
