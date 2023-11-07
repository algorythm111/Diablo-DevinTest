namespace EM.BusinessLogic.FxRates
{
    public class FxRateBase
    {
        public decimal HighRate { get; set; }
        public decimal LowRate { get; set; }
        public decimal AverageRate { get; set; }
        public decimal OpeningRate { get; set; }
        public decimal ClosingRate { get; set; }
        public decimal? SpecialRate { get; set; }
    }
}
