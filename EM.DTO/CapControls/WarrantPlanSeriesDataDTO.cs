using System;

namespace EM.DTO.CapControls
{
    public class WarrantPlanSeriesDataDTO
    {
        public string ExternalSecuritySeriesKey { get; set; }
        public string SeriesName { get; set; }
        public string ConvertsExtSecuritySeriesKey { get; set; }
        public decimal ExercisePrice { get; set; }
        public int ExpiresInMonths { get; set; }
    }
}
