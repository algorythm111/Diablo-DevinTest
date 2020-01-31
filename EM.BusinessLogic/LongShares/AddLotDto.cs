using EM.BusinessLogic.Helpers;
using Newtonsoft.Json;
using System;

namespace EM.BusinessLogic.LongShares
{
    public class AddLotDto
    {
        public int LotId { get; set; }
        public string AccountNumber { get; set; }
        public string TickerSymbol { get; set; }
        public int NumberOfShares { get; set; }
        public decimal CostBasis { get; set; }
        [JsonConverter(typeof(CustomDateTimeConverterDateOnly))]
        public DateTime AcquisitionDate { get; set; }
        public string ShareSource { get; set; }
    }
}
