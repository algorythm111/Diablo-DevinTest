namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISaveAwardsProcessingResult : ISaveResult
    {
        int TaxEventsProcessed { get; set; }
        int RsuDeferralsProcessed { get; set; }
        int SecurityIssuesProcessed { get; set; }
    }
}