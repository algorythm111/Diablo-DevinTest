using System;
using EM.BusinessLogic.Helpers;
using Newtonsoft.Json;

namespace EM.BusinessLogic.DomainServices.XIgnite.Models
{
    public class XigniteGlobalHistoricalQuotes
    {
        public string Identifier { get; set; }
    
        public string IdentifierType { get; set; }
    
        public XigniteOutcome Outcome { get; set; }
    
        public string Message { get; set; }
    
        public string Identity { get; set; }
    
        public double Delay { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverterDateOnly))]
        public DateTime? StartDate { get; set; }

        [JsonConverter(typeof(CustomDateTimeConverterDateOnly))]
        public DateTime? EndDate { get; set; }

        public XigniteSecurity Security { get; set; }
    
        public XigniteHistoricalQuote[] HistoricalQuotes { get; set; }
    }
}