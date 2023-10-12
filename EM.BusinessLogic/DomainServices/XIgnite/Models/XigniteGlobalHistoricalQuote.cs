namespace EM.BusinessLogic.DomainServices.XIgnite.Models
{
    public class XigniteGlobalHistoricalQuote
    {
        public string Identifier { get; set; }
        public string IdentifierType { get; set; }
        public XigniteOutcome Outcome { get; set; }
        public string Message { get; set; }
        public string Identity { get; set; }
        public double Delay { get; set; }
        public XigniteSecurity Security { get; set; }
        public XigniteHistoricalQuote HistoricalQuote { get; set; }
    }
}