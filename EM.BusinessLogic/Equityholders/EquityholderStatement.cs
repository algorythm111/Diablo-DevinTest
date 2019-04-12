using System;

namespace EM.BusinessLogic.Equityholders
{
    public class EquityholderStatement
    {
        public string GrantNumber { get; set; }
        public DateTime? GrantDate { get; set; }
        public string StockOptionPlanName { get; set; }
        public string OptionTypeCode { get; set; }
        public decimal? GrantPrice { get; set; }
        public decimal? SharesGranted { get; set; }
        public decimal SharesExercised { get; set; }
        public DateTime? VestingStopDate { get; set; }
        public decimal? SharesExercisable { get; set; }
        public decimal? OriginalGrantPrice { get; set; }
        public double TotalPrice { get; set; }
        public DateTime? LastDateToExercise { get; set; }
    }
}
