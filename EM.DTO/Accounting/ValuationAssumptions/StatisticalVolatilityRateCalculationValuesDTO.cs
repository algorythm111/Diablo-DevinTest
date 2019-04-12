using System;
using System.Collections.Generic;

namespace EM.DTO.Accounting.ValuationAssumptions
{
    public class StatisticalVolatilityRateCalculationValuesDTO
    {
        public DateTime? AsOfDate { get; set; }
        public DateTime? BeginDate { get; set; }
        public List<DateTime> BlackOutDates { get; set; }
        public int SecurityId { get; set; }
        public int YearsBeforeAsOfDate { get; set; }
    }
}
