using System;
using EM.BusinessLogic.Interfaces;

namespace EM.BusinessLogic.Awards
{
    public class CustomExpensingDates : BaseEntity
    {
        public int CedId { get; set; }
        public int AwardId { get; set; }
        public int GrantId { get; set; }
        public int CompanyId { get; set; }
        public DateTime? AmortizationStartDate { get; set; }
        public DateTime? AmortizationEndDate { get; set; }
        public decimal? SharesToExpense { get; set; }
        public decimal? FairValuePerShare { get; set; }
        public decimal? Evf { get; set; }
        public decimal? EstForfeitureRate { get; set; }
    }
}
