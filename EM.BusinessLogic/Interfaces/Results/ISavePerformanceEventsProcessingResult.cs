namespace EM.BusinessLogic.Interfaces.Results
{
    public interface ISavePerformanceEventsProcessingResult : ISaveAwardsProcessingResult
    {
        int BankingEventsProcessed { get; set; }
        int PerformanceNqVestingEventProcessed { get; set; }
        int EventsProcessed { get; set; }
        int PiuPerformanceTrueUpEventProcessed { get; set; }
    }
}