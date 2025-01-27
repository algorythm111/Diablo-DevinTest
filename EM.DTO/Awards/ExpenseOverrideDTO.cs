using System;

namespace EM.DTO.Awards
{
    public class ExpenseOverrideDTO
    {
        public DateTime? AsOfDate { get; set; }
        public decimal? ExpenseToDate { get; set; }
        public decimal? CommonEquivalentExpenseToDate { get; set; }
        public decimal? VestedExpense { get; set; }
    }
}
