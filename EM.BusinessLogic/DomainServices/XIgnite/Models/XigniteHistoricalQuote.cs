using System;
using EM.BusinessLogic.Helpers;
using Newtonsoft.Json;

namespace EM.BusinessLogic.DomainServices.XIgnite.Models
{
    public class XigniteHistoricalQuote
    {
        [JsonConverter(typeof(CustomDateTimeConverterDateOnly))]
        public DateTime? Date { get; set; }

        public double Close { get; set; }
    
        public double Open { get; set; }
    
        public double High { get; set; }
    
        public double Low { get; set; }
    
        public double VWAP { get; set; }
    
        public double TWAP { get; set; }
    
        public double Volume { get; set; }
    
        public double PreviousClose { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverterDateOnly))]
        public DateTime? PreviousCloseDate { get; set; }

        public double Change { get; set; }
    
        public double? PercentChange { get; set; }
    
        public string AdjustmentMethodUsed { get; set; }
    
        public double? CumulativeAdjustmentFactor { get; set; }
    
        public string Currency { get; set; }
    
        public string PriceNotation { get; set; }
    
        public string PriceAmount { get; set; }
    }
}