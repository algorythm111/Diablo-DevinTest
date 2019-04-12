using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SaveAwardsProcessingResult : SaveResult, ISaveAwardsProcessingResult
    {
        public int TaxEventsProcessed { get; set; }
        public int RsuDeferralsProcessed { get; set; }
        public int SecurityIssuesProcessed { get; set; }
    }
}