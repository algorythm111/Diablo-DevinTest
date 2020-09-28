using EM.BusinessLogic.Interfaces.Results;

namespace EM.Entities.Results
{
    public class SavePerformanceEventsProcessingResult : SaveAwardsProcessingResult, ISavePerformanceEventsProcessingResult
    {
        public int BankingEventsProcessed { get; set; }
        public int PerformanceNqVestingEventProcessed { get; set; }
        public int EventsProcessed { get; set; }
        public int PiuPerformanceTrueUpEventProcessed { get; set; }
    }
}